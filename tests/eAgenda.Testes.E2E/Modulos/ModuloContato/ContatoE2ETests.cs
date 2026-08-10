using System.Text.RegularExpressions;
using eAgenda.Testes.E2E.Compartilhado;
using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloContato;

[TestClass]
public sealed class ContatoE2ETests : E2ETestsBase
{
    [TestMethod]
    public async Task CT_CON_001_DeveCadastrar_Contato_ComTodosOsCamposPreenchidos()
    {
        ContatoFormPage formPage = new(Page, UrlBase);
        ContatoListarPage listarPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherFormularioAsync("Ana Silva", "ana@email.com", "(49) 99999-0001", "Desenvolvedora", "Empresa X");
        await formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.NomeDoContato("Ana Silva")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CON_010_DeveExibirErro_AoCadastrar_ComEmailDuplicado()
    {
        // CT-CON-010
        await CadastrarContatoAsync("Ana Silva", "duplicado@email.com", "(49) 99999-0001");

        ContatoFormPage formPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherFormularioAsync("Carlos Souza", "duplicado@email.com", "(49) 98888-8888");
        await formPage.ConfirmarAsync();

        await Expect(formPage.MensagemErro.First).ToBeVisibleAsync();
        await Expect(formPage.MensagemErro.First).ToContainTextAsync("Já existe um contato com este email");
    }

    [TestMethod]
    public async Task CT_CON_013_DeveExibirErro_AoCadastrar_ComTelefoneInvalido()
    {
        // CT-CON-013
        ContatoFormPage formPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherFormularioAsync("Ana Silva", "ana@email.com", "12345");
        await formPage.ConfirmarAsync();

        await Expect(formPage.MensagemErro.First).ToBeVisibleAsync();
        await Expect(formPage.MensagemErro.First).ToContainTextAsync("Telefone");
    }

    [TestMethod]
    public async Task CT_CON_015_DeveEditar_Contato_ComDadosValidos()
    {
        await CadastrarContatoAsync("Ana Silva", "ana@email.com", "(49) 99999-0001");

        ContatoFormPage formPage = new(Page, UrlBase);
        ContatoListarPage listarPage = new(Page, UrlBase);

        await listarPage.EditarAsync("Ana Silva");
        await formPage.PreencherFormularioAsync("Ana Clara", "ana.clara@email.com", "(49) 98888-0000");
        await formPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.NomeDoContato("Ana Clara")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CON_019_DeveListar_TodosOsContatosCadastrados()
    {
        await CadastrarContatoAsync("Ana Silva", "ana@email.com", "(49) 99999-0001");
        await CadastrarContatoAsync("Bruno Lima", "bruno@email.com", "(49) 99999-0002");

        ContatoListarPage listarPage = new(Page, UrlBase);
        await listarPage.IrParaAsync();

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.NomeDoContato("Ana Silva")).ToBeVisibleAsync();
        await Expect(listarPage.NomeDoContato("Bruno Lima")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CON_020_DeveExcluir_Contato_SemCompromissosVinculados()
    {
        await CadastrarContatoAsync("Ana Silva", "ana@email.com", "(49) 99999-0001");

        ContatoListarPage listarPage = new(Page, UrlBase);
        ContatoExcluirPage excluirPage = new(Page);

        await listarPage.ExcluirAsync("Ana Silva");

        await Expect(Page).ToHaveURLAsync(new Regex($"{Regex.Escape(UrlBase)}/Contato/Excluir/.*"));
        await Expect(excluirPage.MensagemConfirmacao).ToBeVisibleAsync();
        await excluirPage.ConfirmarAsync();

        await Expect(Page).ToHaveURLAsync(listarPage.Url);
        await Expect(listarPage.NomeDoContato("Ana Silva")).Not.ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_CON_021_DeveExibirErro_AoExcluir_ContatoComCompromissosVinculados()
    {
        // 1. Cadastra o contato
        string nomeContato = "Ana Silva";
        await CadastrarContatoAsync(nomeContato, "ana@email.com", "(49) 99999-0001");

        // 2. Cadastra o compromisso preenchendo todos os campos obrigatórios
        await CadastrarCompromissoVinculadoAsync("Reunião de Alinhamento", nomeContato);

        ContatoListarPage listarPage = new(Page, UrlBase);
        ContatoExcluirPage excluirPage = new(Page);

        // 3. Tenta excluir o contato
        await listarPage.IrParaAsync();
        await listarPage.ExcluirAsync(nomeContato);
        await excluirPage.ConfirmarAsync();

        // 4. Assert: Garante que a mensagem de erro do bloqueio de exclusão é exibida
        ILocator mensagemAlerta = Page.Locator(".alert-danger, .text-danger, .validation-summary-errors");
        await Expect(mensagemAlerta.First).ToBeVisibleAsync();
        await Expect(mensagemAlerta.First).ToContainTextAsync("compromissos");
    }

    private async Task CadastrarCompromissoVinculadoAsync(string assunto, string nomeContato)
    {
        await Page.GotoAsync($"{UrlBase}/Compromisso/Cadastrar");

        await Page.GetByLabel("Assunto").FillAsync(assunto);
        await Page.GetByLabel("Data de Ocorrência").FillAsync(DateTime.Now.AddDays(1).ToString("yyyy-MM-dd"));
        await Page.GetByLabel("Hora de Início").FillAsync("14:00");
        await Page.GetByLabel("Hora de Término").FillAsync("15:00");

        // 💡 Preenche o campo 'Local' obrigatório para compromisso presencial
        await Page.GetByLabel("Local").FillAsync("Sala de Reuniões 01");

        // Seleciona o contato no Select/Dropdown
        ILocator selectContato = Page.GetByLabel("Contato");
        await selectContato.SelectOptionAsync(new SelectOptionValue { Label = nomeContato });

        await Page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();

        // Aguarda a confirmação do cadastro no banco navegando até a listagem
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Compromisso/Listar");
    }

    private async Task CadastrarContatoAsync(string nome, string email, string telefone)
    {
        ContatoFormPage formPage = new(Page, UrlBase);

        await formPage.IrParaCadastroAsync();
        await formPage.PreencherFormularioAsync(nome, email, telefone);
        await formPage.ConfirmarAsync();

        ContatoListarPage listarPage = new(Page, UrlBase);
        await Expect(Page).ToHaveURLAsync(listarPage.Url);
    }
}
