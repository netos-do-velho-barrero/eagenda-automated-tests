using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloCategoria;

public class CategoriaFormPage(IPage page, string urlBase)
{
    private readonly IPage _page = page;
    public string Url { get; } = $"{urlBase}/Categoria/Cadastrar";

    public ILocator CampoTitulo => _page.GetByLabel("Título");
    public ILocator BotaoConfirmar => _page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" });
    public ILocator MensagensErro => _page.Locator(".field-validation-error, .validation-summary-errors");

    public async Task IrParaAsync() => await _page.GotoAsync(Url);

    public async Task PreencherFormularioAsync(string titulo)
    {
        await CampoTitulo.FillAsync(titulo);
    }

    public async Task ConfirmarAsync() => await BotaoConfirmar.ClickAsync();
}
