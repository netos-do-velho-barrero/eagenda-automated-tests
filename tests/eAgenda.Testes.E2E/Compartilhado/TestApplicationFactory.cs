using eAgenda.Infra.Compartilhado.Orm;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Hosting.Server;
using Microsoft.AspNetCore.Hosting.Server.Features;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;

namespace eAgenda.Testes.E2E.Compartilhado;

public sealed class TestApplicationFactory : WebApplicationFactory<Program>
{
    private readonly string nomeBanco;

    public string UrlBase { get; }

    public TestApplicationFactory()
    {
        nomeBanco = $"e2e-{Guid.NewGuid():N}";

        UseKestrel(0);
        StartServer();

        UrlBase = ObterUrlKestrel();
    }

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureAppConfiguration((context, config) =>
        {
            config.AddUserSecrets<Program>();

            // Fornece uma chave de licença dummy para ignorar a validação do NewRelic/Serilog
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Logging:NewRelic:LicenseKey"] = "chave-dummy-para-testes-e2e"
            });
        });

        builder.ConfigureServices(services =>
        {
            services.RemoveAll<DbContextOptions<EAgendaDbContext>>();
            services.RemoveAll<IDbContextOptionsConfiguration<EAgendaDbContext>>();

            services.AddDbContext<EAgendaDbContext>(options =>
            {
                options.UseInMemoryDatabase(nomeBanco);
            });
        });
    }

    private string ObterUrlKestrel()
    {
        IServer servidor = Services.GetRequiredService<IServer>();

        IServerAddressesFeature? enderecos = servidor.Features.Get<IServerAddressesFeature>();

        if (enderecos is null)
            throw new InvalidOperationException("Não foi possível obter a URL do servidor");

        return enderecos.Addresses.Single();
    }
}
