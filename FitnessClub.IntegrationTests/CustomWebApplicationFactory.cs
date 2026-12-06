using FitnessClub.Api.Settings;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Mongo2Go;
using MongoDB.Driver;

namespace FitnessClub.IntegrationTests;

/// <summary>
/// Піднімає FitnessClub.Api у пам'яті та підміняє робочу MongoDB
/// на тимчасовий екземпляр Mongo2Go (MongoDbRunner).
/// </summary>
public class CustomWebApplicationFactory : WebApplicationFactory<Program>
{
    public const string TestDatabaseName = "FitnessClubTestDb";

    private readonly MongoDbRunner _runner = StartRunner();

    /// <summary>
    /// На Linux без libssl1.1 вбудований у Mongo2Go mongod 4.4 не стартує,
    /// тому, якщо в системі встановлено mongod (/usr/bin/mongod), використовуємо його.
    /// Mongo2Go виставляє біт виконання файлу, тому бінарник копіюється у тимчасову теку.
    /// </summary>
    private static MongoDbRunner StartRunner()
    {
        const string systemMongod = "/usr/bin/mongod";
        if (!OperatingSystem.IsLinux() || !File.Exists(systemMongod))
            return MongoDbRunner.Start(singleNodeReplSet: false);

        var root = Path.Combine(Path.GetTempPath(), "mongo2go-system");
        var binDir = Path.Combine(root, "bin");
        var target = Path.Combine(binDir, "mongod");
        if (!File.Exists(target))
        {
            Directory.CreateDirectory(binDir);
            File.Copy(systemMongod, target);
        }
        // Mongo2Go також шукає mongoimport/mongoexport (у тестах не використовуються)
        foreach (var tool in new[] { "mongoimport", "mongoexport" })
        {
            var toolPath = Path.Combine(binDir, tool);
            var systemTool = Path.Combine("/usr/bin", tool);
            if (File.Exists(toolPath)) continue;
            if (File.Exists(systemTool)) File.Copy(systemTool, toolPath);
            else File.WriteAllText(toolPath, "#!/bin/sh\necho \"" + tool + " is not installed\" >&2\nexit 1\n");
        }
        return MongoDbRunner.Start(binariesSearchPatternOverride: "bin",
                                   binariesSearchDirectory: root,
                                   singleNodeReplSet: false);
    }

    public string ConnectionString => _runner.ConnectionString;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            // Замінюємо IMongoClient на клієнт до тимчасової БД
            services.RemoveAll<IMongoClient>();
            services.AddSingleton<IMongoClient>(_ => new MongoClient(_runner.ConnectionString));

            services.Configure<MongoDbSettings>(o =>
            {
                o.ConnectionString = _runner.ConnectionString;
                o.DatabaseName = TestDatabaseName;
            });
        });
    }

    /// <summary>Прямий доступ до тестової БД для Arrange/Assert.</summary>
    public IMongoDatabase GetDatabase() =>
        new MongoClient(_runner.ConnectionString).GetDatabase(TestDatabaseName);

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing) _runner.Dispose();
    }
}
