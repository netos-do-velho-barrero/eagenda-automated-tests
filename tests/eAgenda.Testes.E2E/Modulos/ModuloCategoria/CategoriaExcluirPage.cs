using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloCategoria;

public class CategoriaExcluirPage(IPage page)
{
    private readonly IPage _page = page;

    public ILocator MensagemConfirmacao => _page.GetByText("Deseja realmente excluir esta categoria?", new() { Exact = true });
    public ILocator MensagensErro => _page.Locator(".text-danger, .alert-danger");
    public ILocator BotaoConfirmar => _page.GetByRole(AriaRole.Button, new() { Name = "Confirmar", Exact = true });

    public async Task ConfirmarAsync() => await BotaoConfirmar.ClickAsync();
}
