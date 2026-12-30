using System.Text.Json.Serialization;

var builder = WebApplication.CreateSlimBuilder(args);

builder.Services.AddHealthChecks();
builder.Services.ConfigureHttpJsonOptions(options =>
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, CatalogJsonContext.Default));

var app = builder.Build();

// CATALOG_VERSION is baked into the image at build time (see Dockerfile), so each pushed tag shows its own version.
var version = Environment.GetEnvironmentVariable("CATALOG_VERSION") ?? "1.0.0";
var majorVersion = int.TryParse(version.Split('.')[0], out var major) ? major : 1;
var instanceId = Environment.GetEnvironmentVariable("WEBSITE_INSTANCE_ID") is { Length: > 0 } id ? id[..Math.Min(8, id.Length)] : Environment.MachineName;
var info = new CatalogInfo(version, "Brightwave Digital Agency", instanceId);

var items = CatalogData.All
    .Where(item => item.SinceMajorVersion <= majorVersion)
    .Select(item => new CatalogItem(item.Sku, item.Name, item.Category, item.Summary, item.Indication,
        IsNew: majorVersion > 1 && item.SinceMajorVersion == majorVersion))
    .ToArray();

app.UseDefaultFiles();
app.UseStaticFiles();

app.MapGet("/api/catalog", () => new CatalogResponse(info, items));
app.MapGet("/api/info", () => info);
app.MapHealthChecks("/healthz");

app.Run();

public sealed record CatalogInfo(string Version, string Agency, string Instance);

public sealed record CatalogItem(string Sku, string Name, string Category, string Summary, string Indication, bool IsNew);

public sealed record CatalogResponse(CatalogInfo Info, IReadOnlyList<CatalogItem> Items);

internal sealed record CatalogEntry(string Sku, string Name, string Category, string Summary, string Indication, int SinceMajorVersion = 1);

internal static class CatalogData
{
    // Fictional products. Entries with SinceMajorVersion = 2 only appear once a v2.x image is deployed.
    public static readonly CatalogEntry[] All =
    [
        new("CSD-1001", "Velanimab 150 mg/mL Prefilled Pen", "Immunology",
            "Monoclonal antibody in a single-use prefilled pen for self-administration.",
            "Moderate to severe plaque psoriasis in adults."),
        new("CSD-1002", "Oncoretin 40 mg Tablets", "Oncology",
            "Oral kinase inhibitor taken once daily with or without food.",
            "Advanced renal cell carcinoma after prior therapy."),
        new("CSD-1003", "Hemaclor 500 IU Injection Kit", "Hematology",
            "Recombinant clotting factor supplied with diluent and transfer device.",
            "Prophylaxis and treatment of bleeding in hemophilia A."),
        new("CSD-1004", "Neurovast 25 mg Capsules", "Neurology",
            "Extended-release capsule for once-daily dosing.",
            "Relapsing forms of multiple sclerosis."),
        new("CSD-1005", "Respizan 100 mcg Inhaler", "Respiratory",
            "Metered-dose inhaler with dose counter, 120 actuations.",
            "Maintenance treatment of severe eosinophilic asthma."),
        new("CSD-1006", "Dermalix 2% Topical Gel", "Dermatology",
            "Non-greasy topical gel applied twice daily.",
            "Moderate atopic dermatitis in patients aged 12 and over."),
        new("CSD-1007", "Cardiolen 10 mg/mL Infusion", "Cardiology",
            "Concentrate for intravenous infusion, hospital and clinic use.",
            "Acute decompensated heart failure."),
        new("CSD-1008", "Rarexa 300 mg Enzyme Therapy", "Rare Disease",
            "Lyophilized enzyme replacement therapy, shipped frozen.",
            "Long-term treatment of Fabry disease."),
        new("CSD-1009", "Influvane 75 mg Capsules", "Infectious Disease",
            "Seasonal antiviral capsule, five-day course.",
            "Treatment of uncomplicated influenza in adults.", SinceMajorVersion: 2),
        new("CSD-1010", "Glucarex 1 mg Prefilled Syringe", "Endocrinology",
            "Weekly injection in a ready-to-use prefilled syringe.",
            "Type 2 diabetes as an adjunct to diet and exercise.", SinceMajorVersion: 2),
    ];
}

[JsonSerializable(typeof(CatalogResponse))]
[JsonSerializable(typeof(CatalogInfo))]
[JsonSourceGenerationOptions(PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase)]
internal partial class CatalogJsonContext : JsonSerializerContext;
