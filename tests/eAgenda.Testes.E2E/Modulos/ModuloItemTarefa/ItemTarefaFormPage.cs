using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloItemTarefa;

public class ItemTarefaFormPage(IPage page)
{
    public ILocator MensagemErro => page.Locator(".alert-danger, .text-danger");

    public async Task PreencherEAdicionarItemAsync(string titulo)
    {
        await page.GetByLabel("Novo Item").FillAsync(titulo);
        await page.GetByRole(AriaRole.Button, new() { Name = "Adicionar" }).ClickAsync();
    }
}
