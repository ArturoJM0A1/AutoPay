using System.Text.Json;
using AutoPay.Models;

namespace AutoPay.Services;

/// <summary>
/// Small, file-backed store for the single-workspace demo.
/// Replace this service with a tenant-aware database and payment gateway before production use.
/// </summary>
public sealed class PaymentStore
{
    private readonly string _filePath;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private readonly JsonSerializerOptions _jsonOptions = new() { WriteIndented = true, PropertyNameCaseInsensitive = true };
    private AppData? _data;

    public PaymentStore(IWebHostEnvironment environment)
    {
        _filePath = Path.Combine(environment.ContentRootPath, "App_Data", "autopay-store.json");
    }

    public async Task<AppSnapshot> GetSnapshotAsync()
    {
        await EnsureLoadedAsync();
        await _gate.WaitAsync();
        try
        {
            var data = _data!;
            return new AppSnapshot
            {
                Metrics = new DashboardMetrics
                {
                    TotalBalance = data.Metrics.TotalBalance,
                    MonthlyProfit = data.Metrics.MonthlyProfit,
                    MonthlyPayments = data.Metrics.MonthlyPayments,
                    HealthyDays = data.Metrics.HealthyDays
                },
                Payments = data.Payments.Select(Clone).ToArray(),
                Methods = data.Methods.Select(Clone).ToArray(),
                Transactions = data.Transactions.Select(Clone).ToArray(),
                Customers = data.Customers.Select(Clone).ToArray(),
                Settings = Clone(data.Settings)
            };
        }
        finally { _gate.Release(); }
    }

    public async Task AddPaymentAsync(ScheduledPayment payment)
    {
        await EnsureLoadedAsync();
        await _gate.WaitAsync();
        try
        {
            var item = Clone(payment);
            item.Id = Guid.NewGuid();
            item.Status = "Scheduled";
            _data!.Payments.Insert(0, item);
            await PersistLockedAsync();
        }
        finally { _gate.Release(); }
    }

    public async Task UpdatePaymentStatusAsync(Guid id, string status)
    {
        await EnsureLoadedAsync();
        await _gate.WaitAsync();
        try
        {
            var payment = _data!.Payments.FirstOrDefault(x => x.Id == id);
            if (payment is null) return;

            payment.Status = status;
            if (status == "Paid" && !_data.Transactions.Any(x => x.Reference == $"AP-{id.ToString("N")[..8].ToUpperInvariant()}"))
            {
                _data.Transactions.Insert(0, new TransactionRecord
                {
                    Name = payment.Name,
                    Reference = $"AP-{id.ToString("N")[..8].ToUpperInvariant()}",
                    Amount = payment.Amount,
                    Date = DateTime.Now,
                    Status = "Completed",
                    Method = payment.Method
                });
                _data.Metrics.MonthlyPayments += payment.Amount;
            }

            await PersistLockedAsync();
        }
        finally { _gate.Release(); }
    }

    public async Task SetMethodActiveAsync(Guid id, bool active)
    {
        await EnsureLoadedAsync();
        await _gate.WaitAsync();
        try
        {
            var method = _data!.Methods.FirstOrDefault(x => x.Id == id);
            if (method is null) return;
            method.IsActive = active;
            await PersistLockedAsync();
        }
        finally { _gate.Release(); }
    }

    public async Task SetCustomerStatusAsync(Guid id, string status)
    {
        await EnsureLoadedAsync();
        await _gate.WaitAsync();
        try
        {
            var customer = _data!.Customers.FirstOrDefault(x => x.Id == id);
            if (customer is null) return;
            customer.Status = status;
            await PersistLockedAsync();
        }
        finally { _gate.Release(); }
    }

    public async Task SaveSettingsAsync(WorkspaceSettings settings)
    {
        await EnsureLoadedAsync();
        await _gate.WaitAsync();
        try
        {
            _data!.Settings = Clone(settings);
            await PersistLockedAsync();
        }
        finally { _gate.Release(); }
    }

    private async Task EnsureLoadedAsync()
    {
        if (_data is not null) return;

        await _gate.WaitAsync();
        try
        {
            if (_data is not null) return;

            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            if (File.Exists(_filePath))
            {
                await using var stream = File.OpenRead(_filePath);
                _data = await JsonSerializer.DeserializeAsync<AppData>(stream, _jsonOptions) ?? CreateDemoData();
                if (EnsureCategoryCoverage(_data))
                {
                    await PersistLockedAsync();
                }
            }
            else
            {
                _data = CreateDemoData();
                await PersistLockedAsync();
            }
        }
        finally { _gate.Release(); }
    }

    private static bool EnsureCategoryCoverage(AppData data)
    {
        // Migrate old local workspaces that were created before the Salary category existed.
        // Keep all existing user data and add a single sample payroll record only when needed.
        if (data.Payments.Any(p => p.Category.Equals("Salary", StringComparison.OrdinalIgnoreCase)))
        {
            return false;
        }

        data.Payments.Add(new ScheduledPayment
        {
            Name = "Nómina de operaciones",
            Category = "Salary",
            Amount = 18500m,
            DueDate = DateTime.Today.AddDays(2),
            Frequency = "Monthly",
            Method = "Wise",
            Customer = data.Settings.WorkspaceName
        });

        return true;
    }

    private async Task PersistLockedAsync()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
        await using var stream = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.None, 4096, useAsync: true);
        await JsonSerializer.SerializeAsync(stream, _data, _jsonOptions);
    }

    private static AppData CreateDemoData()
    {
        var today = DateTime.Today;
        return new AppData
        {
            Payments =
            [
                new() { Name = "Nómina de operaciones", Category = "Salary", Amount = 18500m, DueDate = today.AddDays(2), Frequency = "Monthly", Method = "Wise", Customer = "Northstar Studio" },
                new() { Name = "Nómina de contratistas", Category = "Salary", Amount = 6200m, DueDate = today.AddDays(16), Frequency = "Monthly", Method = "Bank transfer", Customer = "Northstar Studio" },
                new() { Name = "Infraestructura en la nube", Category = "Tools", Amount = 215m, DueDate = today.AddDays(5), Frequency = "Monthly", Method = "Visa •• 4242", Customer = "Northstar Studio" },
                new() { Name = "Plataforma de analítica", Category = "Tools", Amount = 120m, DueDate = today.AddDays(12), Frequency = "Monthly", Method = "Wise", Customer = "Northstar Studio" },
                new() { Name = "Software de trabajo", Category = "Software", Amount = 75m, DueDate = today.AddDays(3), Frequency = "Monthly", Method = "Wise", Customer = "Northstar Studio" },
                new() { Name = "Suite de diseño", Category = "Software", Amount = 42m, DueDate = today.AddDays(18), Frequency = "Monthly", Method = "Visa •• 4242", Customer = "Northstar Studio" },
                new() { Name = "Campaña de crecimiento", Category = "Promotion", Amount = 480m, DueDate = today.AddDays(10), Frequency = "Quarterly", Method = "Wise", Customer = "Northstar Studio" },
                new() { Name = "Presupuesto de publicidad", Category = "Promotion", Amount = 360m, DueDate = today.AddDays(24), Frequency = "Monthly", Method = "Visa •• 4242", Customer = "Northstar Studio" },
                new() { Name = "Renta de oficina", Category = "Rent", Amount = 1250m, DueDate = today.AddDays(15), Frequency = "Monthly", Method = "Bank transfer", Customer = "Northstar Studio" },
                new() { Name = "Almacenamiento de equipo", Category = "Rent", Amount = 180m, DueDate = today.AddDays(20), Frequency = "Monthly", Method = "Bank transfer", Customer = "Northstar Studio" },
                new() { Name = "Recursos de diseño", Category = "Learning", Amount = 39m, DueDate = today.AddDays(21), Frequency = "Monthly", Method = "Visa •• 4242", Customer = "Northstar Studio" },
                new() { Name = "Curso de liderazgo de producto", Category = "Learning", Amount = 129m, DueDate = today.AddDays(27), Frequency = "Quarterly", Method = "Wise", Customer = "Northstar Studio" }
            ],
            Methods =
            [
                new() { Provider = "Wise", Detail = "Business account · USD", LastFour = "9081", IsActive = true, IsDefault = true, Accent = "green" },
                new() { Provider = "Dropbox Storage", Detail = "Cloud subscription", LastFour = "—", IsActive = true, IsDefault = false, Accent = "blue" },
                new() { Provider = "Visa Business", Detail = "Corporate card", LastFour = "4242", IsActive = true, IsDefault = false, Accent = "violet" }
            ],
            Transactions =
            [
                new() { Name = "Software de trabajo", Reference = "AP-92A13F0C", Amount = 75m, Date = today.AddDays(-1), Status = "Completed", Method = "Wise" },
                new() { Name = "Infraestructura en la nube", Reference = "AP-61C9B21D", Amount = 215m, Date = today.AddDays(-2), Status = "Completed", Method = "Visa •• 4242" },
                new() { Name = "Equipo de diseño de producto", Reference = "AP-44D8E10B", Amount = 890m, Date = today.AddDays(-4), Status = "Completed", Method = "Wise" },
                new() { Name = "Plataforma de analítica", Reference = "AP-710F2A90", Amount = 120m, Date = today.AddDays(-6), Status = "Pending", Method = "Visa •• 4242" },
                new() { Name = "Renovación de dominio", Reference = "AP-15C0D8A2", Amount = 24m, Date = today.AddDays(-9), Status = "Completed", Method = "Bank transfer" }
            ],
            Customers =
            [
                new() { Name = "Maya Chen", Email = "maya@northstar.example", Company = "Northstar Studio", Plan = "Enterprise", MonthlySpend = 2490m, Status = "Active" },
                new() { Name = "Oliver Grant", Email = "oliver@atlas.example", Company = "Atlas Works", Plan = "Professional", MonthlySpend = 890m, Status = "Active" },
                new() { Name = "Sofia Reyes", Email = "sofia@form.example", Company = "Form & Field", Plan = "Professional", MonthlySpend = 640m, Status = "Active" },
                new() { Name = "Noah Williams", Email = "noah@mono.example", Company = "Mono Labs", Plan = "Starter", MonthlySpend = 180m, Status = "Paused" }
            ],
            Metrics = new DashboardMetrics(),
            Settings = new WorkspaceSettings()
        };
    }

    private static ScheduledPayment Clone(ScheduledPayment x) => new()
    {
        Id = x.Id, Name = x.Name, Category = x.Category, Amount = x.Amount, DueDate = x.DueDate,
        Frequency = x.Frequency, Method = x.Method, Customer = x.Customer, Status = x.Status
    };

    private static PaymentMethod Clone(PaymentMethod x) => new()
    {
        Id = x.Id, Provider = x.Provider, Detail = x.Detail, LastFour = x.LastFour,
        IsActive = x.IsActive, IsDefault = x.IsDefault, Accent = x.Accent
    };

    private static TransactionRecord Clone(TransactionRecord x) => new()
    {
        Id = x.Id, Name = x.Name, Reference = x.Reference, Amount = x.Amount,
        Date = x.Date, Status = x.Status, Method = x.Method
    };

    private static CustomerRecord Clone(CustomerRecord x) => new()
    {
        Id = x.Id, Name = x.Name, Email = x.Email, Company = x.Company,
        Plan = x.Plan, MonthlySpend = x.MonthlySpend, Status = x.Status
    };

    private static WorkspaceSettings Clone(WorkspaceSettings x) => new()
    {
        WorkspaceName = x.WorkspaceName, BillingEmail = x.BillingEmail, Currency = x.Currency,
        EmailNotifications = x.EmailNotifications, WeeklySummary = x.WeeklySummary, RequireApproval = x.RequireApproval
    };
}
