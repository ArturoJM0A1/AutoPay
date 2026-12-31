namespace AutoPay.Models;

public static class DisplayText
{
    public static string Category(string value) => value switch
    {
        "All" => "Todas",
        "Salary" => "Nómina",
        "Tools" => "Herramientas",
        "Software" => "Software",
        "Promotion" => "Promoción",
        "Rent" => "Renta",
        "Learning" => "Aprendizaje",
        _ => value
    };

    public static string Status(string value) => value switch
    {
        "Scheduled" => "Programado",
        "Paid" => "Pagado",
        "Cancelled" => "Cancelado",
        "Completed" => "Completado",
        "Pending" => "Pendiente",
        "Active" => "Activo",
        "Paused" => "En pausa",
        _ => value
    };

    public static string Frequency(string value) => value switch
    {
        "Weekly" => "Cada semana",
        "Monthly" => "Cada mes",
        "Quarterly" => "Cada trimestre",
        "Yearly" => "Cada año",
        "One-time" => "Una sola vez",
        _ => value
    };

    public static string Method(string value) => value switch
    {
        "Bank transfer" => "Transferencia bancaria",
        "Dropbox Storage" => "Almacenamiento Dropbox",
        _ => value
    };

    public static string Plan(string value) => value switch
    {
        "Enterprise" => "Corporativo",
        "Professional" => "Profesional",
        "Starter" => "Inicial",
        _ => value
    };

    public static string PaymentName(string value) => value switch
    {
        "Operations payroll" => "Nómina de operaciones",
        "Contractor payroll" => "Nómina de contratistas",
        "Cloud infrastructure" => "Infraestructura en la nube",
        "Analytics platform" => "Plataforma de analítica",
        "Workspace software" => "Software de trabajo",
        "Design suite" => "Suite de diseño",
        "Growth campaign" => "Campaña de crecimiento",
        "Paid media budget" => "Presupuesto de publicidad",
        "Office lease" => "Renta de oficina",
        "Equipment storage" => "Almacenamiento de equipo",
        "Design resources" => "Recursos de diseño",
        "Product leadership course" => "Curso de liderazgo de producto",
        "Product design team" => "Equipo de diseño de producto",
        "Domain renewal" => "Renovación de dominio",
        _ => value
    };
}

public sealed record CategoryDefinition(
    string Slug,
    string Key,
    string Name,
    string Kicker,
    string Headline,
    string Description,
    string Icon,
    string Theme,
    string ShortDescription,
    string InsightTitle,
    string InsightDescription);

public static class CategoryCatalog
{
    public static IReadOnlyList<CategoryDefinition> All { get; } =
    [
        new("nomina", "Salary", "Nómina", "PERSONAS Y COMPENSACIÓN", "La inversión empieza con tu equipo.", "Organiza salarios, honorarios y compromisos con las personas que hacen avanzar el negocio.", "↗", "category-salary", "Salarios, honorarios y equipo.", "Una operación que cuida a su equipo.", "Reúne fechas de pago, importes y compromisos de nómina en un mismo lugar."),
        new("herramientas", "Tools", "Herramientas", "INFRAESTRUCTURA Y OPERACIÓN", "Todo lo que mantiene el trabajo en marcha.", "Controla servicios técnicos, infraestructura y herramientas esenciales para la operación diaria.", "⌘", "category-tools", "Infraestructura y servicios esenciales.", "Tu operación, siempre visible.", "Identifica los servicios próximos a renovarse y cuánto representan en tu presupuesto."),
        new("software", "Software", "Software", "LICENCIAS Y SUSCRIPCIONES", "Tu espacio digital, bajo control.", "Mantén visibles las aplicaciones, licencias y renovaciones que sostienen tu flujo de trabajo.", "◉", "category-software", "Aplicaciones, licencias y renovaciones.", "Menos sorpresas en cada renovación.", "Consulta los importes y fechas de tus suscripciones para anticipar el siguiente ciclo."),
        new("promocion", "Promotion", "Promoción", "MARKETING Y CRECIMIENTO", "Cada campaña merece un presupuesto claro.", "Ordena publicidad, campañas y acciones de crecimiento sin perder de vista el gasto comprometido.", "✳", "category-promotion", "Campañas y crecimiento de audiencia.", "Haz que cada inversión tenga seguimiento.", "Visualiza compromisos de promoción y prioriza las próximas fechas de pago."),
        new("renta", "Rent", "Renta", "ESPACIOS E INSTALACIONES", "Una base estable para tu operación.", "Planifica alquileres, oficinas, espacios de trabajo y gastos recurrentes de instalaciones.", "⌂", "category-rent", "Oficinas, espacios y arrendamientos.", "La estabilidad también se planifica.", "Ten a la vista los vencimientos de renta y los costes ligados a tus instalaciones."),
        new("aprendizaje", "Learning", "Aprendizaje", "FORMACIÓN Y DESARROLLO", "Invierte en lo que tu equipo puede llegar a ser.", "Administra cursos, formación y recursos para desarrollar nuevas capacidades profesionales.", "✦", "category-learning", "Cursos y desarrollo profesional.", "El conocimiento también tiene un calendario.", "Organiza cursos, licencias educativas y compromisos de formación.")
    ];

    public static CategoryDefinition? FindBySlug(string? slug) =>
        All.FirstOrDefault(c => c.Slug.Equals(slug, StringComparison.OrdinalIgnoreCase));

    public static CategoryDefinition? FindByKey(string? key) =>
        All.FirstOrDefault(c => c.Key.Equals(key, StringComparison.OrdinalIgnoreCase));
}
