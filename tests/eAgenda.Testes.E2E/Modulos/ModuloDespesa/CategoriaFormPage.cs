using System.Text.RegularExpressions;
using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloDespesa;

public sealed class DespesaFormPage(
    IPage page,
    string urlBase
)
{
    public string UrlCadastrar => $"{urlBase}/Despesa/Cadastrar";

    public ILocator MensagemErro => page.Locator(".field-validation-error, .validation-summary-errors, .text-danger, .alert-danger");

    public async Task IrParaCadastroAsync()
    {
        await page.GotoAsync(UrlCadastrar);
    }

    public async Task PreencherFormularioAsync(
        string descricao,
        string valor,
        string dataOcorrencia,
        string formaPagamento,
        string[]? categorias = null
    )
    {
        // Descrição
        ILocator inputDescricao = page.GetByLabel(new Regex("Descrição|Descricao", RegexOptions.IgnoreCase))
            .Or(page.Locator("input[name*='Descricao'], input[name*='descricao']"));
        await inputDescricao.FillAsync(descricao);

        // Valor (Trata vírgula para compatibilidade com input type="number")
        string valorSanitizado = valor.Replace(",", ".");
        ILocator inputValor = page.GetByLabel(new Regex("Valor", RegexOptions.IgnoreCase))
            .Or(page.Locator("input[name*='Valor'], input[name*='valor']"));
        await inputValor.FillAsync(valorSanitizado);

        // Data de Ocorrência
        ILocator inputData = page.GetByLabel(new Regex("Data", RegexOptions.IgnoreCase))
            .Or(page.Locator("input[type='date']"));
        await inputData.FillAsync(dataOcorrencia);

        // Forma de Pagamento
        ILocator selectForma = page.GetByLabel(new Regex("Forma", RegexOptions.IgnoreCase))
            .Or(page.Locator("select[name*='FormaPagamento'], select[name*='formaPagamento']"));

        try
        {
            await selectForma.SelectOptionAsync(new SelectOptionValue { Label = formaPagamento });
        }
        catch
        {
            await selectForma.SelectOptionAsync(new SelectOptionValue { Index = 1 });
        }

        // Categorias (Checkboxes)
        if (categorias != null)
        {
            foreach (string categoria in categorias)
            {
                ILocator checkbox = page.GetByLabel(categoria)
                    .Or(page.GetByText(categoria));
                await checkbox.ClickAsync();
            }
        }
    }

    public async Task ConfirmarAsync()
    {
        await page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();
    }
}
