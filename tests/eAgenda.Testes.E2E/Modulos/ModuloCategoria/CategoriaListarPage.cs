using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloCategoria;

public class CategoriaListarPage(IPage page, string urlBase)
{
    private readonly IPage _page = page;
    public string Url { get; } = $"{urlBase}/Categoria/Listar";

    public async Task IrParaAsync() => await _page.GotoAsync(Url);

    public ILocator ObterLinhaPorTitulo(string titulo) => _page.GetByText(titulo);

    public async Task EditarAsync(string titulo)
    {
        ILocator linha = _page.Locator(".card", new PageLocatorOptions { HasText = titulo });
        await linha.GetByRole(AriaRole.Link, new() { Name = "Editar" }).ClickAsync();
    }

    public async Task ExcluirAsync(string titulo)
    {
        ILocator linha = _page.Locator(".card", new PageLocatorOptions { HasText = titulo });
        await linha.GetByRole(AriaRole.Link, new() { Name = "Excluir" }).ClickAsync();
    }
}
