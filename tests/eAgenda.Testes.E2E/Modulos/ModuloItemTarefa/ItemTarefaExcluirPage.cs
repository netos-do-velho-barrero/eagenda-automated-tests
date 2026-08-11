using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloItemTarefa;

public class ItemTarefaExcluirPage(IPage page)
{
    public async Task RemoverItemAsync(string tituloItem)
    {
        var itemRow = page.Locator(".list-group-item").Filter(new() { HasText = tituloItem });
        await itemRow.GetByRole(AriaRole.Button, new() { Name = "Remover" }).ClickAsync();
    }
}
