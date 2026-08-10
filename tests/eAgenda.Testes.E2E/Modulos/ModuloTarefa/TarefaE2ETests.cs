using eAgenda.Testes.E2E.Compartilhado;
using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloTarefa;

[TestClass]
public sealed class TarefaE2ETests : E2ETestsBase
{
    private TarefaFormPage _formPage = null!;
    private TarefaListarPage _listarPage = null!;
    private TarefaExcluirPage _excluirPage = null!;

    [TestInitialize]
    public void SetupPages()
    {
        _formPage = new TarefaFormPage(Page, UrlBase);
        _listarPage = new TarefaListarPage(Page, UrlBase);
        _excluirPage = new TarefaExcluirPage(Page);
    }

    [TestMethod]
    public async Task CT_TRF_001_DeveCadastrar_TarefaComDadosValidos()
    {
        await _formPage.IrParaCadastrarAsync();
        await _formPage.PreencherFormularioAsync("Estudar para Prova", "Alta");
        await _formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
        await Expect(_listarPage.ObterCardPorTitulo("Estudar para Prova")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_TRF_002_DeveExibirErro_AoCadastrarTarefaComTituloEmBranco()
    {
        await _formPage.IrParaCadastrarAsync();
        await _formPage.PreencherFormularioAsync("", "Normal");
        await _formPage.ConfirmarAsync();

        await Expect(_formPage.MensagensErro.First).ToBeVisibleAsync();
        await Expect(_formPage.MensagensErro.First).ToContainTextAsync("Título");
    }

    [TestMethod]
    public async Task CT_TRF_003_DeveConcluirEObter100PorCento_EmTarefaSemItens()
    {
        await CT_TRF_001_DeveCadastrar_TarefaComDadosValidos();

        await _listarPage.AlternarConclusaoAsync("Estudar para Prova");

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
        await Expect(_listarPage.ObterCardPorTitulo("Estudar para Prova")).ToContainTextAsync("100%");
        await Expect(_listarPage.ObterCardPorTitulo("Estudar para Prova")).ToContainTextAsync("Concluída");
    }

    [TestMethod]
    public async Task CT_TRF_004_DeveExcluir_TarefaCadastrada()
    {
        await CT_TRF_001_DeveCadastrar_TarefaComDadosValidos();

        await _listarPage.ExcluirAsync("Estudar para Prova");
        await Expect(_excluirPage.MensagemConfirmacao).ToBeVisibleAsync();
        await _excluirPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
        await Expect(Page.Locator(".card")).ToHaveCountAsync(0);
    }
}
