using System.Text.RegularExpressions;
using eAgenda.Testes.E2E.Compartilhado;
using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloDespesa;

[TestClass]
public sealed class DespesaE2ETests : E2ETestsBase
{
    [TestMethod]
    public async Task CT_DES_001_DeveCadastrar_Despesa_ComTodosOsCamposPreenchidos()
    {
        string nomeCategoria = $"Categoria_{Guid.NewGuid().ToString()[..5]}";
        await CadastrarCategoriaAsync(nomeCategoria);

        DespesaFormPage formPage = new(Page, UrlBase);
        DespesaListarPage listarPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherFormularioAsync(
            "Almoço de Negócios",
            "150.00",
            DateTime.Now.ToString("yyyy-MM-dd"),
            "PIX",
            [nomeCategoria]
        );
        await formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.DescricaoDaDespesa("Almoço de Negócios")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_DES_005_DeveExibirErro_AoCadastrar_ComDescricaoInvalida()
    {
        DespesaFormPage formPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherFormularioAsync(
            "A", // Descrição com menos de 2 caracteres
            "50.00",
            DateTime.Now.ToString("yyyy-MM-dd"),
            "À Vista"
        );
        await formPage.ConfirmarAsync();

        await Expect(formPage.MensagemErro.First).ToBeVisibleAsync();
        await Expect(formPage.MensagemErro.First).ToContainTextAsync("Descrição");
    }

    [TestMethod]
    public async Task CT_DES_008_DeveEditar_Despesa_ComDadosValidos()
    {
        await CadastrarDespesaAsync("Almoço", "50.00", "À Vista");

        DespesaFormPage formPage = new(Page, UrlBase);
        DespesaListarPage listarPage = new(Page, UrlBase);

        await listarPage.IrParaAsync();
        await listarPage.EditarAsync("Almoço");
        await formPage.PreencherFormularioAsync(
            "Jantar de Negócios",
            "200.00",
            DateTime.Now.ToString("yyyy-MM-dd"),
            "Cartão de Crédito"
        );
        await formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.DescricaoDaDespesa("Jantar de Negócios")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_DES_011_DeveListar_TodasAsDespesasCadastradas()
    {
        await CadastrarDespesaAsync("Almoço", "50.00", "À Vista");
        await CadastrarDespesaAsync("Uber", "25.00", "PIX");

        DespesaListarPage listarPage = new(Page, UrlBase);
        await listarPage.IrParaAsync();

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.DescricaoDaDespesa("Almoço")).ToBeVisibleAsync();
        await Expect(listarPage.DescricaoDaDespesa("Uber")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_DES_012_DeveExcluir_Despesa()
    {
        await CadastrarDespesaAsync("Lanche", "30.00", "À Vista");

        DespesaListarPage listarPage = new(Page, UrlBase);
        DespesaExcluirPage excluirPage = new(Page);

        await listarPage.IrParaAsync();
        await listarPage.ExcluirAsync("Lanche");

        await Expect(Page).ToHaveURLAsync(new Regex($"{Regex.Escape(UrlBase)}/Despesa/Excluir/.*"));
        await Expect(excluirPage.MensagemConfirmacao).ToBeVisibleAsync();
        await excluirPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.DescricaoDaDespesa("Lanche")).Not.ToBeVisibleAsync();
    }

    #region --- MÉTODOS DE APOIO ---

    private async Task CadastrarCategoriaAsync(string titulo)
    {
        await Page.GotoAsync($"{UrlBase}/Categoria/Cadastrar");
        await Page.GetByLabel("Título").FillAsync(titulo);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Categoria/Listar");
    }

    private async Task CadastrarDespesaAsync(string descricao, string valor, string formaPagamento)
    {
        string nomeCategoria = $"Cat_{Guid.NewGuid().ToString()[..5]}";
        await CadastrarCategoriaAsync(nomeCategoria);

        DespesaFormPage formPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherFormularioAsync(
            descricao,
            valor,
            DateTime.Now.ToString("yyyy-MM-dd"),
            formaPagamento,
            [nomeCategoria]
        );
        await formPage.ConfirmarAsync();

        DespesaListarPage listarPage = new(Page, UrlBase);
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
    }

    #endregion
}
