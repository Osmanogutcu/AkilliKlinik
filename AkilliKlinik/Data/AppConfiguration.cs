using System.IO;
using Microsoft.Extensions.Configuration;

namespace AkilliKlinik.Data;

public static class AppConfiguration
{
    private static readonly Lazy<IConfigurationRoot> _configuration = new(() =>
    {
        var basePath = File.Exists(Path.Combine(AppContext.BaseDirectory, "appsettings.json"))
            ? AppContext.BaseDirectory
            : Directory.GetCurrentDirectory();

        return new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: false)
            .Build();
    });

    public static IConfigurationRoot Current => _configuration.Value;

    public static string? ConnectionString => Current.GetConnectionString("DefaultConnection");
}

