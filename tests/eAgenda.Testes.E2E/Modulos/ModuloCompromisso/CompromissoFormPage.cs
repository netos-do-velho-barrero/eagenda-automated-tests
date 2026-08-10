using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloCompromisso;

public class CompromissoFormPage(IPage page, string urlBase)
{
    private readonly IPage _page = page;
    public string Url { get; } = $"{urlBase}/Compromisso/Cadastrar";

    public ILocator CampoAssunto => _page.GetByLabel("Assunto");
    public ILocator CampoData => _page.GetByLabel("Data de Ocorrência");
    public ILocator CampoHoraInicio => _page.GetByLabel("Hora de Início");
    public ILocator CampoHoraTermino => _page.GetByLabel("Hora de Término");
    public ILocator CampoTipo => _page.GetByLabel("Tipo de Compromisso");
    public ILocator CampoContato => _page.GetByLabel("Contato");
    public ILocator CampoLocal => _page.GetByLabel("Local");
    public ILocator CampoLink => _page.GetByLabel("Link");
    public ILocator BotaoConfirmar => _page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" });
    public ILocator MensagensErro => _page.Locator(".field-validation-error, .validation-summary-errors");

    public async Task IrParaAsync() => await _page.GotoAsync(Url);

    public async Task PreencherFormularioAsync(string assunto, DateTime data, string inicio, string termino, string tipo, string? local = null, string? link = null, string? nomeContato = null)
    {
        await CampoAssunto.FillAsync(assunto);
        await CampoData.FillAsync(data.ToString("yyyy-MM-dd"));
        await CampoHoraInicio.FillAsync(inicio);
        await CampoHoraTermino.FillAsync(termino);
        await CampoTipo.SelectOptionAsync(new[] { tipo });

        if (!string.IsNullOrEmpty(nomeContato))
            await CampoContato.SelectOptionAsync(new SelectOptionValue { Label = nomeContato });

        if (!string.IsNullOrEmpty(local)) await CampoLocal.FillAsync(local);
        if (!string.IsNullOrEmpty(link)) await CampoLink.FillAsync(link);
    }

    public async Task ConfirmarAsync() => await BotaoConfirmar.ClickAsync();
}
