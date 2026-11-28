using Microsoft.EntityFrameworkCore;
using ProjectBuilder.Api.Domain;

namespace ProjectBuilder.Api.Persistence.Seeding;

/// <summary>
/// Templates that ship with ProjectBuilder. Seeding is idempotent: a template whose key
/// already exists is left alone, so restarting the app never creates duplicates.
/// Placeholders: {ProjectName} is replaced when a run starts.
/// </summary>
internal static class BuiltInTemplates
{
    public static async Task SeedAsync(DbContext context, CancellationToken ct)
    {
        var db = (AppDbContext)context;
        foreach (var template in All())
        {
            if (!await db.Templates.AnyAsync(t => t.Key == template.Key, ct))
            {
                db.Templates.Add(template);
            }
        }

        await db.SaveChangesAsync(ct);
    }

    private static IEnumerable<ProjectTemplate> All()
    {
        yield return DotnetAspireBlazor();
    }

    /// <summary>The setup we did by hand while building ProjectBuilder itself.</summary>
    private static ProjectTemplate DotnetAspireBlazor()
    {
        var t = ProjectTemplate.Create(
            key: "dotnet-aspire-blazor",
            name: ".NET 10 + Aspire + Blazor",
            description: "Minimal API, Blazor Server arayüzü ve PostgreSQL; Aspire ile birlikte çalışır.");

        t.AddStep("Ortam kontrolü",
            "Kurulu .NET SDK'larını listeler. Doğru SDK yoksa sonraki adımlar başarısız olur.",
            "dotnet", "--list-sdks");

        t.AddStep("Git deposu",
            "Her adımı ayrı bir commit olarak kaydedebilmek için git en başta başlatılır.",
            "git", "init -b main");

        t.AddStep("Solution",
            "Tüm projeleri bir arada tutan solution dosyası (.slnx) oluşturulur.",
            "dotnet", "new sln -n {ProjectName}");

        t.AddStep("Aspire AppHost",
            "Uygulamanın tüm parçalarını (API, arayüz, veritabanı) birlikte başlatan orkestrasyon projesi.",
            "dotnet", "new aspire-apphost -n {ProjectName}.AppHost -o src/{ProjectName}.AppHost");

        t.AddStep("Service Defaults",
            "Loglama, izleme, health check ve hata toleransı için tüm servislerin paylaştığı ortak proje.",
            "dotnet", "new aspire-servicedefaults -n {ProjectName}.ServiceDefaults -o src/{ProjectName}.ServiceDefaults");

        t.AddStep("API projesi",
            "İş mantığının ve veritabanı erişiminin bulunduğu Minimal API projesi.",
            "dotnet", "new webapi -n {ProjectName}.Api -o src/{ProjectName}.Api");

        t.AddStep("Blazor arayüzü",
            "Server interaktivite modunda Blazor uygulaması; tarayıcıyla canlı bağlantı kurar.",
            "dotnet", "new blazor -n {ProjectName}.Web -o src/{ProjectName}.Web --interactivity Server");

        t.AddStep("Projeleri solution'a ekle",
            "Oluşturulan projeler solution'a eklenir, böylece tek komutla derlenebilir.",
            "dotnet", "sln add src/{ProjectName}.AppHost src/{ProjectName}.ServiceDefaults src/{ProjectName}.Api src/{ProjectName}.Web");

        t.AddStep("İlk derleme",
            "Her şeyin hatasız derlendiğini doğrulayan kontrol noktası.",
            "dotnet", "build");

        return t;
    }
}
