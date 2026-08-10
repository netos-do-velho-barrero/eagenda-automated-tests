using Serilog;
using Serilog.Core;
using Serilog.Events;
using Microsoft.Extensions.Configuration;

namespace eAgenda.Infra.Compartilhado.Logging;

public static class SerilogFactory
{
    public static Logger Create(IConfiguration configuration)
    {
        string caminhoAppData = Environment
            .GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

        string caminhoDiretorio = Path.Combine(caminhoAppData, "eAgenda");

        Directory.CreateDirectory(caminhoDiretorio);

        string caminhoLogs = Path.Combine(caminhoDiretorio, "erro.log");

        LoggerConfiguration loggerConfiguration = new LoggerConfiguration()
            .MinimumLevel.Information()
            .MinimumLevel.Override("Microsoft.AspNetCore", LogEventLevel.Warning)
            .Enrich.FromLogContext()
            .WriteTo.Console()
            .WriteTo.File(
                caminhoLogs,
                rollingInterval: RollingInterval.Day,
                restrictedToMinimumLevel: LogEventLevel.Error
            );

        NewRelicOptions newRelicOptions = configuration
            .GetSection(NewRelicOptions.SectionName)
            .Get<NewRelicOptions>() ?? new NewRelicOptions();

        // Em vez de dar throw, só anexa o NewRelic SE a LicenseKey estiver preenchida.
        // Se estiver vazia (como no ambiente de testes ou dev local), ele ignora o NewRelic e segue o jogo.
        if (!string.IsNullOrWhiteSpace(newRelicOptions.LicenseKey))
        {
            loggerConfiguration.WriteTo.NewRelicLogs(
                endpointUrl: newRelicOptions.EndpointUrl,
                applicationName: newRelicOptions.ApplicationName,
                licenseKey: newRelicOptions.LicenseKey
            );
        }

        return loggerConfiguration.CreateLogger();
    }
}
