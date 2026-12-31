using System.ComponentModel.DataAnnotations;

namespace AutoPay.Models;

public sealed class AppData
{
    public DashboardMetrics Metrics { get; set; } = new();
    public List<ScheduledPayment> Payments { get; set; } = [];
    public List<PaymentMethod> Methods { get; set; } = [];
    public List<TransactionRecord> Transactions { get; set; } = [];
    public List<CustomerRecord> Customers { get; set; } = [];
    public WorkspaceSettings Settings { get; set; } = new();
}

public sealed class DashboardMetrics
{
    public decimal TotalBalance { get; set; } = 990815m;
    public decimal MonthlyProfit { get; set; } = 170520m;
    public decimal MonthlyPayments { get; set; } = 64520m;
    public int HealthyDays { get; set; } = 11;
}

public sealed class ScheduledPayment
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required(ErrorMessage = "El nombre del pago es obligatorio."), StringLength(80, MinimumLength = 2, ErrorMessage = "El nombre debe tener entre 2 y 80 caracteres.")]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Category { get; set; } = "Software";

    [Range(1, 100000000, ErrorMessage = "El importe debe ser mayor que cero.")]
    public decimal Amount { get; set; } = 75m;

    public DateTime DueDate { get; set; } = DateTime.Today.AddDays(1);
    public string Frequency { get; set; } = "Monthly";
    public string Method { get; set; } = "Wise";
    public string Customer { get; set; } = "Internal";
    public string Status { get; set; } = "Scheduled";
}

public sealed class PaymentMethod
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Provider { get; set; } = string.Empty;
    public string Detail { get; set; } = string.Empty;
    public string LastFour { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public bool IsDefault { get; set; }
    public string Accent { get; set; } = "blue";
}

public sealed class TransactionRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Reference { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; } = DateTime.Today;
    public string Status { get; set; } = "Completed";
    public string Method { get; set; } = "Wise";
}

public sealed class CustomerRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Company { get; set; } = string.Empty;
    public string Plan { get; set; } = "Professional";
    public decimal MonthlySpend { get; set; }
    public string Status { get; set; } = "Active";
    public string Initials => string.Join("", Name.Split(' ', StringSplitOptions.RemoveEmptyEntries).Take(2).Select(x => char.ToUpperInvariant(x[0])));
}

public sealed class WorkspaceSettings
{
    [Required(ErrorMessage = "El nombre del espacio es obligatorio."), StringLength(60, ErrorMessage = "El nombre no puede superar los 60 caracteres.")]
    public string WorkspaceName { get; set; } = "Northstar Studio";

    [Required(ErrorMessage = "El correo de facturación es obligatorio."), EmailAddress(ErrorMessage = "Escribe una dirección de correo válida.")]
    public string BillingEmail { get; set; } = "finance@northstar.example";

    public string Currency { get; set; } = "USD";
    public bool EmailNotifications { get; set; } = true;
    public bool WeeklySummary { get; set; } = true;
    public bool RequireApproval { get; set; } = false;
}

public sealed class AppSnapshot
{
    public DashboardMetrics Metrics { get; init; } = new();
    public IReadOnlyList<ScheduledPayment> Payments { get; init; } = [];
    public IReadOnlyList<PaymentMethod> Methods { get; init; } = [];
    public IReadOnlyList<TransactionRecord> Transactions { get; init; } = [];
    public IReadOnlyList<CustomerRecord> Customers { get; init; } = [];
    public WorkspaceSettings Settings { get; init; } = new();
}
