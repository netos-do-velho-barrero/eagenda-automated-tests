using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloDespesa;

public sealed class DespesaListarPage(
    IPage page,
    string urlBase
)
{
    public string Url => $"{urlBase}/Despesa/Listar";

    public ILocator Titulo => page.GetByRole(
        AriaRole.Heading,
        new() { Name = "Listagem de Despesas" }
    );

    public ILocator DescricaoDaDespesa(string descricao) => page.GetByText(
        descricao,
        new() { Exact = true }
    );

    public async Task IrParaAsync()
    {
        await page.GotoAsync(Url);
    }

    public async Task EditarAsync(string descricao)
    {
        await ElementoPorDescricao(descricao).GetByRole(
            AriaRole.Link,
            new() { Name = "Editar", Exact = true }
        ).ClickAsync();
    }

    public async Task ExcluirAsync(string descricao)
    {
        await ElementoPorDescricao(descricao).GetByRole(
            AriaRole.Link,
            new() { Name = "Excluir", Exact = true }
        ).ClickAsync();
    }

    private ILocator ElementoPorDescricao(string descricao)
    {
        ILocator elementoTexto = DescricaoDaDespesa(descricao);
        // Suporta tanto layout em Cards quanto Linhas de Tabela (tr)
        return page.Locator(".card, tr").Filter(new() { Has = elementoTexto });
    }
}
