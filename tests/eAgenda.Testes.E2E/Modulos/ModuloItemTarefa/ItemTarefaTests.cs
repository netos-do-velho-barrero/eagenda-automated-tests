using eAgenda.Testes.E2E.Compartilhado;
using Microsoft.Playwright;

namespace eAgenda.Testes.E2E.Modulos.ModuloItemTarefa;

[TestClass]
public sealed class ItemTarefaTests : E2ETestsBase
{
    [TestMethod]
    public async Task CT_ITT_001_DeveAdicionar_Item_A_UmaTarefaExistente()
    {
        // Arrange: Prepara o cenário criando a tarefa base e acessando a aba de itens
        await CadastrarTarefaEIrParaItensAsync("Tarefa CT 001");
        ItemTarefaFormPage form = new(Page);
        ItemTarefaListarPage listar = new(Page);

        // Act: Preenche o formulário e envia o novo item
        await form.PreencherEAdicionarItemAsync("Item 1");

        // Assert: Verifica se o item criado foi renderizado na tela
        await Expect(listar.ItemPorTitulo("Item 1")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_ITT_002_DeveExibirErro_AoAdicionarItem_SemInformarOTitulo()
    {
        await CadastrarTarefaEIrParaItensAsync("Tarefa CT 002");
        ItemTarefaFormPage form = new(Page);

        // Act: Tenta enviar o formulário com título em branco
        await form.PreencherEAdicionarItemAsync("");

        // Assert: Garante que a mensagem de validação de erro foi exibida
        await Expect(form.MensagemErro.First).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_ITT_003_DeveExibirErro_AoAdicionarItem_ComTituloAbaixoDoMinimo()
    {
        await CadastrarTarefaEIrParaItensAsync("Tarefa CT 003");
        ItemTarefaFormPage form = new(Page);

        // Act: Tenta cadastrar um item com apenas 1 caractere (mínimo é 2)
        await form.PreencherEAdicionarItemAsync("A");

        // Assert: Valida a exibição do alerta de erro
        await Expect(form.MensagemErro.First).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_ITT_004_DeveExibirErro_AoAdicionarItem_ComTituloAcimaDoMaximo()
    {
        await CadastrarTarefaEIrParaItensAsync("Tarefa CT 004");
        ItemTarefaFormPage form = new(Page);

        // Act: Tenta cadastrar com 101 caracteres (máximo é 100)
        await form.PreencherEAdicionarItemAsync(new string('A', 101));

        // Assert: Valida se o sistema barrou a inserção
        await Expect(form.MensagemErro.First).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_ITT_005_DeveExibirErro_AoAdicionarItem_SemVinculoComUmaTarefa()
    {
        // Act: Força navegação direta para um Guid de tarefa inexistente
        await Page.GotoAsync($"{UrlBase}/Tarefa/GerenciarItens/{Guid.NewGuid()}");

        // Assert: Valida redirecionamento para a listagem e exibição de alerta
        await Expect(Page).ToHaveURLAsync($"{UrlBase}/Tarefa/Listar");
        await Expect(Page.Locator(".alert-danger")).ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_ITT_006_DeveAtualizarPercentual_AoConcluirUmItem()
    {
        await CadastrarTarefaEIrParaItensAsync("Tarefa CT 006");
        ItemTarefaFormPage form = new(Page);
        ItemTarefaListarPage listar = new(Page);

        // Arrange: Cadastra dois itens na tarefa
        await form.PreencherEAdicionarItemAsync("Item 1");
        await form.PreencherEAdicionarItemAsync("Item 2");

        // Act: Conclui o primeiro item (1 de 2 = 50%)
        await listar.AlternarConclusaoItemAsync("Item 1");

        // Assert: Verifica se o badge de percentual atualizou para 50%
        await Expect(listar.BadgePercentual).ToHaveTextAsync("50%");
    }

    [TestMethod]
    public async Task CT_ITT_007_DeveLevarTarefaA100PorCento_AoConcluirTodosOsItens()
    {
        await CadastrarTarefaEIrParaItensAsync("Tarefa CT 007");
        ItemTarefaFormPage form = new(Page);
        ItemTarefaListarPage listar = new(Page);

        // Arrange & Act: Adiciona e conclui o único item da tarefa
        await form.PreencherEAdicionarItemAsync("Item Unico");
        await listar.AlternarConclusaoItemAsync("Item Unico");

        // Assert: Valida o cálculo de 100% de conclusão
        await Expect(listar.BadgePercentual).ToHaveTextAsync("100%");
    }

    [TestMethod]
    public async Task CT_ITT_008_DeveReduzirPercentual_AoReabrirUmItemConcluido()
    {
        await CadastrarTarefaEIrParaItensAsync("Tarefa CT 008");
        ItemTarefaFormPage form = new(Page);
        ItemTarefaListarPage listar = new(Page);

        await form.PreencherEAdicionarItemAsync("Item 1");

        // Act: Conclui o item e em seguida clica para reabri-lo
        await listar.AlternarConclusaoItemAsync("Item 1");
        await listar.AlternarConclusaoItemAsync("Item 1");

        // Assert: Confirma que o progresso regrediu para 0%
        await Expect(listar.BadgePercentual).ToHaveTextAsync("0%");
    }

    [TestMethod]
    public async Task CT_ITT_009_DeveRecalcularPercentual_AoRemoverUmItem()
    {
        await CadastrarTarefaEIrParaItensAsync("Tarefa CT 009");
        ItemTarefaFormPage form = new(Page);
        ItemTarefaListarPage listar = new(Page);
        ItemTarefaExcluirPage excluir = new(Page);

        // Arrange: Cria 2 itens e conclui apenas 1 (fica em 50%)
        await form.PreencherEAdicionarItemAsync("Item 1");
        await form.PreencherEAdicionarItemAsync("Item 2");
        await listar.AlternarConclusaoItemAsync("Item 1");

        // Act: Remove o item que estava pendente
        await excluir.RemoverItemAsync("Item 2");

        // Assert: Valida recalculo automático para 100% (1 de 1 concluído)
        await Expect(listar.BadgePercentual).ToHaveTextAsync("100%");
    }

    [TestMethod]
    public async Task CT_ITT_010_DeveRemoverOUltimoItemDeUmaTarefa()
    {
        await CadastrarTarefaEIrParaItensAsync("Tarefa CT 010");
        ItemTarefaFormPage form = new(Page);
        ItemTarefaListarPage listar = new(Page);
        ItemTarefaExcluirPage excluir = new(Page);

        // Arrange & Act: Cria e remove o único item
        await form.PreencherEAdicionarItemAsync("Item Unico");
        await excluir.RemoverItemAsync("Item Unico");

        // Assert: Garante que o item foi removido do DOM
        await Expect(listar.ItemPorTitulo("Item Unico")).Not.ToBeVisibleAsync();
    }

    [TestMethod]
    public async Task CT_ITT_011_EditarTitulo_NaoSuportadoPelaAplicacao()
    {
        // Funcionalidade não disponível no Controller/View Razor atual da aplicação
        await Task.CompletedTask;
    }

    [TestMethod]
    public async Task CT_ITT_012_DeveListarOsItensDeUmaTarefa()
    {
        await CadastrarTarefaEIrParaItensAsync("Tarefa CT 012");
        ItemTarefaFormPage form = new(Page);
        ItemTarefaListarPage listar = new(Page);

        // Act: Insere múltiplos itens
        await form.PreencherEAdicionarItemAsync("Item A");
        await form.PreencherEAdicionarItemAsync("Item B");

        // Assert: Valida a presença de ambos na listagem
        await Expect(listar.ItemPorTitulo("Item A")).ToBeVisibleAsync();
        await Expect(listar.ItemPorTitulo("Item B")).ToBeVisibleAsync();
    }

    private async Task CadastrarTarefaEIrParaItensAsync(string titulo)
    {
        // Método auxiliar para criar a tarefa no sistema
        await Page.GotoAsync($"{UrlBase}/Tarefa/Cadastrar");
        await Page.GetByLabel("Título").FillAsync(titulo);
        await Page.GetByRole(AriaRole.Button, new() { Name = "Confirmar" }).ClickAsync();

        // Localiza o card da tarefa criada e navega para gerenciar seus itens
        var card = Page.Locator(".card").Filter(new() { HasText = titulo });
        await card.GetByRole(AriaRole.Link, new() { Name = "Itens" }).ClickAsync();
    }
}
