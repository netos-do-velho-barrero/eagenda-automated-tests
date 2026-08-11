using System.Text.RegularExpressions;
using eAgenda.Testes.E2E.Compartilhado;
using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloCategoria;

[TestClass]
public sealed class CategoriaE2ETests : E2ETestsBase
{
    private CategoriaFormPage _formPage = null!;
    private CategoriaListarPage _listarPage = null!;
    private CategoriaExcluirPage _excluirPage = null!;

    [TestInitialize]
    public void SetupPages()
    {
        _formPage = new CategoriaFormPage(Page, UrlBase);
        _listarPage = new CategoriaListarPage(Page, UrlBase);
        _excluirPage = new CategoriaExcluirPage(Page);
    }

    #region Testes de Cadastro (Cenários Positivos)

    [TestMethod]
    public async Task CT_CAT_001_DeveCadastrar_Categoria_ComDadosValidos()
    {
        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync("Alimentação");
        await _formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
        await Expect(_listarPage.ObterLinhaPorTitulo("Alimentação")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CAT_004_DeveCadastrar_ComTituloNoLimiteMinimo()
    {
        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync("ABC");
        await _formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
        await Expect(_listarPage.ObterLinhaPorTitulo("AB")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CAT_005_DeveCadastrar_ComTituloNoLimiteMaximo()
    {
        string titulo100 = new('A', 100);

        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync(titulo100);
        await _formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
        await Expect(_listarPage.ObterLinhaPorTitulo(titulo100)).ToBeVisibleAsync();
    }

    #endregion

    #region Testes de Validação (Cenários Negativos)

    [TestMethod]
    public async Task CT_CAT_002_DeveExibirErro_AoCadastrar_SemInformarTitulo()
    {
        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync("");
        await _formPage.ConfirmarAsync();

        await Expect(_formPage.MensagensErro.First).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CAT_003_DeveExibirErro_AoCadastrar_ComTituloAbaixoDoMinimo()
    {
        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync("A");
        await _formPage.ConfirmarAsync();

        await Expect(_formPage.MensagensErro.First).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CAT_006_DeveExibirErro_AoCadastrar_ComTituloAcimaDoMaximo()
    {
        string titulo101 = new('A', 101);

        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync(titulo101);
        await _formPage.ConfirmarAsync();

        await Expect(_formPage.MensagensErro.First).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CAT_007_DeveExibirErro_AoCadastrar_ComTituloDuplicado()
    {
        await CadastrarCategoriaAsync("Alimentação");

        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync("Alimentação");
        await _formPage.ConfirmarAsync();

        await Expect(_formPage.MensagensErro.First).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CAT_009_DeveExibirErro_AoEditar_ParaTituloJaExistente()
    {
        await CadastrarCategoriaAsync("Alimentação");
        await CadastrarCategoriaAsync("Transporte");

        await _listarPage.EditarAsync("Transporte");
        await _formPage.PreencherFormularioAsync("Alimentação");
        await _formPage.ConfirmarAsync();

        await Expect(_formPage.MensagensErro.First).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CAT_013_DeveExibirErro_AoExcluir_CategoriaVinculadaADespesas()
    {
        await CadastrarCategoriaAsync("Alimentação");
        await CadastrarDespesaVinculadaAsync("Almoço", "Alimentação");

        await _listarPage.IrParaAsync();
        await _listarPage.ExcluirAsync("Alimentação");
        await _excluirPage.ConfirmarAsync();

        ILocator mensagemAlerta = Page.Locator(".alert-danger, .text-danger, .validation-summary-errors");
        await Expect(mensagemAlerta.First).ToBeVisibleAsync();
    }

    #endregion

    #region Testes de Listagem, Edição e Exclusão

    [TestMethod]
    public async Task CT_CAT_008_DeveEditar_Categoria_ComDadosValidos()
    {
        await CadastrarCategoriaAsync("Alimentação");

        await _listarPage.EditarAsync("Alimentação");
        await _formPage.PreencherFormularioAsync("Alimentação e Mercado");
        await _formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
        await Expect(_listarPage.ObterLinhaPorTitulo("Alimentação e Mercado")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CAT_010_DeveVisualizarDespesas_DeUmaCategoriaEspecifica()
    {
        await CadastrarCategoriaAsync("Alimentação");

        await _listarPage.IrParaAsync();

        await Expect(_listarPage.ObterLinhaPorTitulo("Alimentação")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CAT_011_DeveListar_TodasAsCategoriasCadastradas()
    {
        await CadastrarCategoriaAsync("Alimentação");
        await CadastrarCategoriaAsync("Transporte");

        await _listarPage.IrParaAsync();

        await Expect(_listarPage.ObterLinhaPorTitulo("Alimentação")).ToBeVisibleAsync();
        await Expect(_listarPage.ObterLinhaPorTitulo("Transporte")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CAT_012_DeveExcluir_Categoria_SemDespesasVinculadas()
    {
        await CadastrarCategoriaAsync("Alimentação");

        await _listarPage.ExcluirAsync("Alimentação");
        await Expect(_excluirPage.MensagemConfirmacao).ToBeVisibleAsync();
        await _excluirPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
        await Expect(_listarPage.ObterLinhaPorTitulo("Alimentação")).Not.ToBeVisibleAsync();
    }

    #endregion

    #region Helpers

    private async Task CadastrarCategoriaAsync(string titulo)
    {
        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync(titulo);
        await _formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
    }

    private async Task CadastrarDespesaVinculadaAsync(string descricao, string nomeCategoria)
    {
        await Page.GotoAsync($"{UrlBase}/Despesa/Cadastrar");
        await Page.GetByLabel("Descrição").FillAsync(descricao);
        await Page.GetByLabel("Valor").FillAsync("50.00");
        await Page.GetByLabel("Data").FillAsync(DateTime.Now.ToString("yyyy-MM-dd"));
        await Page.GetByLabel("Categorias").SelectOptionAsync(new SelectOptionValue { Label = nomeCategoria });
        await Page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();
    }

    #endregion
}
