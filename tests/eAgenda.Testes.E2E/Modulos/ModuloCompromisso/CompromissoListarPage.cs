using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloCompromisso;

public class CompromissoListarPage(IPage page, string urlBase)
{
    private readonly IPage _page = page;
    public string Url { get; } = $"{urlBase}/Compromisso/Listar";

    public async Task IrParaAsync() => await _page.GotoAsync(Url);

    public ILocator ObterLinhaPorAssunto(string assunto) => _page.GetByText(assunto);

    public async Task EditarAsync(string assunto)
    {
        ILocator linha = _page.Locator(".card", new PageLocatorOptions { HasText = assunto });
        await linha.GetByRole(AriaRole.Link, new() { Name = "Editar" }).ClickAsync();
    }

    public async Task ExcluirAsync(string assunto)
    {
        ILocator linha = _page.Locator(".card", new PageLocatorOptions { HasText = assunto });
        await linha.GetByRole(AriaRole.Link, new() { Name = "Excluir" }).ClickAsync();
    }
}
