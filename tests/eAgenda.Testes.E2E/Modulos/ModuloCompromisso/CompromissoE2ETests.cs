using eAgenda.Testes.E2E.Compartilhado;
using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloCompromisso;

[TestClass]
public sealed class CompromissoE2ETests : E2ETestsBase
{
    private CompromissoFormPage _formPage = null!;
    private CompromissoListarPage _listarPage = null!;
    private CompromissoExcluirPage _excluirPage = null!;

    [TestInitialize]
    public void SetupPages()
    {
        _formPage = new CompromissoFormPage(Page, UrlBase);
        _listarPage = new CompromissoListarPage(Page, UrlBase);
        _excluirPage = new CompromissoExcluirPage(Page);
    }

    #region Testes de Cadastro (Cenários Positivos)

    [TestMethod]
    public async Task CT_CMP_001_DeveCadastrar_CompromissoPresencial_ComDadosValidos()
    {
        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync("Reunião Presencial", DateTime.Today.AddDays(1), "14:00", "15:00", "Presencial", local: "Sala 01");
        await _formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
        await Expect(_listarPage.ObterLinhaPorAssunto("Reunião Presencial")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CMP_004_DeveCadastrar_CompromissoVinculadoAContato()
    {
        // Helper para garantir que o contato existe
        await CadastrarContatoHelperAsync("Ana Silva", "ana@email.com", "(49) 99999-0001");

        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync("Alinhamento", DateTime.Today.AddDays(1), "16:00", "17:00", "Presencial", local: "Sala 02", nomeContato: "Ana Silva");
        await _formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
        await Expect(_listarPage.ObterLinhaPorAssunto("Ana Silva")).ToBeVisibleAsync();
    }

    #endregion

    #region Testes de Validação (Cenários Negativos)

    [TestMethod]
    public async Task CT_CMP_009_DeveExibirErro_AoCadastrarPresencialSemLocal()
    {
        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync("Sem Local", DateTime.Today.AddDays(1), "14:00", "15:00", "Presencial");
        await _formPage.ConfirmarAsync();

        await Expect(_formPage.MensagensErro.First).ToBeVisibleAsync();
        await Expect(_formPage.MensagensErro.First).ToContainTextAsync("Local");
    }

    [TestMethod]
    public async Task CT_CMP_014_DeveExibirErro_QuandoHouverSobreposicaoDeHorario()
    {
        // 1. Cadastra o primeiro
        await CT_CMP_001_DeveCadastrar_CompromissoPresencial_ComDadosValidos();

        // 2. Tenta cadastrar o segundo no mesmo horário
        await _formPage.IrParaAsync();
        await _formPage.PreencherFormularioAsync("Conflitante", DateTime.Today.AddDays(1), "14:30", "15:30", "Presencial", local: "Sala 02");
        await _formPage.ConfirmarAsync();

        await Expect(_formPage.MensagensErro.First).ToBeVisibleAsync();
        await Expect(_formPage.MensagensErro.First).ToContainTextAsync("intervalo de horário");
    }

    #endregion

    #region Testes de Edição e Exclusão

    [TestMethod]
    public async Task CT_CMP_025_DeveExcluir_CompromissoCadastrado()
    {
        await CT_CMP_001_DeveCadastrar_CompromissoPresencial_ComDadosValidos();

        await _listarPage.ExcluirAsync("Reunião Presencial");
        await Expect(_excluirPage.MensagemConfirmacao).ToBeVisibleAsync();
        await _excluirPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(_listarPage.Url);
        await Expect(_listarPage.ObterLinhaPorAssunto("Reunião Presencial")).Not.ToBeVisibleAsync();
    }

    #endregion

    private async Task CadastrarContatoHelperAsync(string nome, string email, string telefone)
    {
        await Page.GotoAsync($"{UrlBase}/Contato/Cadastrar");
        await Page.GetByLabel("Nome").FillAsync(nome);
        await Page.GetByLabel("E-mail").FillAsync(email);
        await Page.GetByLabel("Telefone").FillAsync(telefone);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();
    }
}
