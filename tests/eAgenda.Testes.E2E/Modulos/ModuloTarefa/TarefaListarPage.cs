using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloTarefa;

public class TarefaListarPage(IPage page, string urlBase)
{
    private readonly IPage _page = page;
    public string Url { get; } = $"{urlBase}/Tarefa/Listar";

    public async Task IrParaAsync() => await _page.GotoAsync(Url);

    public ILocator ObterCardPorTitulo(string titulo) =>
        _page.Locator(".card", new PageLocatorOptions { HasText = titulo });

    public async Task EditarAsync(string titulo)
    {
        ILocator card = ObterCardPorTitulo(titulo);
        await card.GetByRole(AriaRole.Link, new() { Name = "Editar" }).ClickAsync();
    }

    public async Task ExcluirAsync(string titulo)
    {
        ILocator card = ObterCardPorTitulo(titulo);
        await card.GetByRole(AriaRole.Link, new() { Name = "Excluir" }).ClickAsync();
    }

    public async Task AlternarConclusaoAsync(string titulo)
    {
        ILocator card = ObterCardPorTitulo(titulo);
        await card.GetByRole(AriaRole.Button, new() { Name = "Concluir" }).ClickAsync();
    }
}
