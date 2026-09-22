using HappreeTool.Constants;
using Microsoft.Extensions.Configuration;

namespace HappreeTool.Configurations
{
    public static class ConfigurationLoader
    {
        public static readonly string Environment =
            System.Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") ?? "Production";

        public static string DomainBaseSettingsPath = FormatBaseSettingsPath(HappreeConsts.Domain);
        public static string DomainEnvSettingsPath = FormatEnvSettingsPath(HappreeConsts.Domain);
        public static string InfrastructureBaseSettingsPath = FormatBaseSettingsPath(HappreeConsts.Infrastructure);
        public static string InfrastructureEnvSettingsPath = FormatEnvSettingsPath(HappreeConsts.Infrastructure);
        public static string ApplicationBaseSettingsPath = FormatBaseSettingsPath(HappreeConsts.Application);
        public static string ApplicationEnvSettingsPath = FormatEnvSettingsPath(HappreeConsts.Application);

        public static IConfiguration LoadModuleConfiguration(string basePath,
                                                             string moduleName,
                                                             IConfiguration? baseConfiguration = null)
        {
            var builder = new ConfigurationBuilder()
                .SetBasePath(basePath);

            if (baseConfiguration != null)
            {
                builder.AddConfiguration(baseConfiguration);
            }

            return builder
                .AddJsonFile($"appsettings/appsettings.{moduleName}.json", optional: false, reloadOnChange: true)
                .AddJsonFile($"appsettings/appsettings.{moduleName}.{Environment}.json", optional: false,
                    reloadOnChange: true)
                .Build();
        }

        private static string FormatBaseSettingsPath(string moduleName)
            => Path.Combine(AppContext.BaseDirectory, "appsettings", $"appsettings.{moduleName}.json");

        private static string FormatEnvSettingsPath(string moduleName)
            => Path.Combine(AppContext.BaseDirectory, "appsettings", $"appsettings.{moduleName}.{Environment}.json");
    }
}