using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloTarefa;

public class TarefaFormPage(IPage page, string urlBase)
{
    private readonly IPage _page = page;
    public string UrlCadastrar { get; } = $"{urlBase}/Tarefa/Cadastrar";

    public ILocator CampoTitulo => _page.GetByLabel("Título");
    public ILocator CampoPrioridade => _page.GetByLabel("Prioridade");
    public ILocator BotaoConfirmar => _page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" });
    public ILocator MensagensErro => _page.Locator(".field-validation-error, .validation-summary-errors");

    public async Task IrParaCadastrarAsync() => await _page.GotoAsync(UrlCadastrar);

    public async Task PreencherFormularioAsync(string titulo, string prioridade)
    {
        await CampoTitulo.FillAsync(titulo);
        await CampoPrioridade.SelectOptionAsync(new[] { prioridade });
    }

    public async Task ConfirmarAsync() => await BotaoConfirmar.ClickAsync();
}
