using eAgenda.Dominio.Modulos.ModuloTarefa;

namespace eAgenda.Testes.Unidade.Modulos.ModuloTarefa;

[TestClass]
public sealed class ItemTarefaTests
{
    #region --- Testes de Validação e Limites ---

    [TestMethod]
    public void Validar_SemInformarTitulo_DeveRetornarErro()
    {
        // CT-ITT-002: Adicionar item sem informar o título
        // Arrange
        ItemTarefa item = new ItemTarefa(titulo: "");

        // Act
        List<string> erros = item.Validar();

        // Assert
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros.First());
    }

    [TestMethod]
    public void Validar_ComTituloAbaixoDoMinimo_DeveRetornarErro()
    {
        // CT-ITT-003: Adicionar item com título abaixo do mínimo (1 caractere)
        // Arrange
        ItemTarefa item = new ItemTarefa(titulo: "A");

        // Act
        List<string> erros = item.Validar();

        // Assert
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros.First());
    }

    [TestMethod]
    public void Validar_ComTituloAcimaDoMaximo_DeveRetornarErro()
    {
        // CT-ITT-004: Adicionar item com título acima do máximo (101 caracteres)
        // Arrange
        ItemTarefa item = new ItemTarefa(titulo: new string('A', 101));

        // Act
        List<string> erros = item.Validar();

        // Assert
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros.First());
    }

    #endregion

    #region --- Testes de Gerenciamento e Associação de Itens ---

    [TestMethod]
    public void AdicionarItem_EmTarefaExistente_DeveAdicionarComSucesso()
    {
        // CT-ITT-001: Adicionar item a uma tarefa existente
        // Arrange
        Tarefa tarefa = new Tarefa("Planejar Projeto", PrioridadeTarefa.Alta);
        ItemTarefa item = new ItemTarefa("Definir escopo");

        // Act
        tarefa.AdicionarItem(item);

        // Assert
        Assert.AreEqual(1, tarefa.Itens.Count);
        Assert.AreEqual("Definir escopo", tarefa.Itens.First().Titulo);
    }

    [TestMethod]
    public void EditarTitulo_ComDadosValidos_DeveAtualizarTituloDoItem()
    {
        // CT-ITT-011: Editar o título de um item existente
        // Arrange
        ItemTarefa item = new ItemTarefa("Título Antigo");

        // Act
        item.Titulo = "Título Atualizado";

        // Assert
        Assert.AreEqual("Título Atualizado", item.Titulo);
    }

    [TestMethod]
    public void ListarItens_DeUmaTarefa_DeveRetornarColecaoDeItens()
    {
        // CT-ITT-012: Listar os itens de uma tarefa
        // Arrange
        Tarefa tarefa = new Tarefa("Tarefa Exemplo", PrioridadeTarefa.Normal);
        tarefa.AdicionarItem(new ItemTarefa("Item 1"));
        tarefa.AdicionarItem(new ItemTarefa("Item 2"));

        // Act
        var itens = tarefa.Itens;

        // Assert
        Assert.AreEqual(2, itens.Count);
    }

    #endregion

    #region --- Testes de Conclusão e Percentual ---

    [TestMethod]
    public void ConcluirItem_DeveAtualizarPercentualDaTarefa()
    {
        // CT-ITT-006: Concluir um item atualiza o percentual da tarefa
        // Arrange
        Tarefa tarefa = new Tarefa("Tarefa Exemplo", PrioridadeTarefa.Alta);
        ItemTarefa item1 = new ItemTarefa("Item 1");
        ItemTarefa item2 = new ItemTarefa("Item 2");
        tarefa.AdicionarItem(item1);
        tarefa.AdicionarItem(item2);

        // Act
        tarefa.AlterarConclusaoItem(item1.Id, true);

        // Assert
        Assert.AreEqual(50, tarefa.PercentualConcluido);
    }

    [TestMethod]
    public void ConcluirTodosOsItens_DeveLevarTarefaA100PorCento()
    {
        // CT-ITT-007: Concluir todos os itens leva a tarefa a 100%
        // Arrange
        Tarefa tarefa = new Tarefa("Tarefa Exemplo", PrioridadeTarefa.Alta);
        ItemTarefa item1 = new ItemTarefa("Item 1");
        tarefa.AdicionarItem(item1);

        // Act
        tarefa.AlterarConclusaoItem(item1.Id, true);

        // Assert
        Assert.AreEqual(100, tarefa.PercentualConcluido);
        Assert.IsTrue(tarefa.Concluida);
    }

    [TestMethod]
    public void ReabrirItemConcluido_DeveReduzirPercentualDaTarefa()
    {
        // CT-ITT-008: Reabrir um item concluído reduz o percentual
        // Arrange
        Tarefa tarefa = new Tarefa("Tarefa Exemplo", PrioridadeTarefa.Alta);
        ItemTarefa item1 = new ItemTarefa("Item 1");
        tarefa.AdicionarItem(item1);
        tarefa.AlterarConclusaoItem(item1.Id, true);

        // Act
        tarefa.AlterarConclusaoItem(item1.Id, false);

        // Assert
        Assert.AreEqual(0, tarefa.PercentualConcluido);
        Assert.IsFalse(tarefa.Concluida);
    }

    #endregion

    #region --- Testes de Remoção de Itens ---

    [TestMethod]
    public void RemoverItem_DeveRecalcularPercentualDaTarefa()
    {
        // CT-ITT-009: Remover um item recalcula o percentual da tarefa
        // Arrange
        Tarefa tarefa = new Tarefa("Tarefa Exemplo", PrioridadeTarefa.Normal);
        ItemTarefa item1 = new ItemTarefa("Item 1");
        ItemTarefa item2 = new ItemTarefa("Item 2");
        tarefa.AdicionarItem(item1);
        tarefa.AdicionarItem(item2);
        tarefa.AlterarConclusaoItem(item1.Id, true); // 50%

        // Act
        tarefa.RemoverItem(item2.Id);

        // Assert
        Assert.AreEqual(1, tarefa.Itens.Count);
        Assert.AreEqual(100, tarefa.PercentualConcluido);
    }

    [TestMethod]
    public void RemoverUltimoItem_DeveDeixarListaVaziaERecalcularPercentual()
    {
        // CT-ITT-010: Remover o último item de uma tarefa
        // Arrange
        Tarefa tarefa = new Tarefa("Tarefa Exemplo", PrioridadeTarefa.Normal);
        ItemTarefa item1 = new ItemTarefa("Item 1");
        tarefa.AdicionarItem(item1);

        // Act
        tarefa.RemoverItem(item1.Id);

        // Assert
        Assert.AreEqual(0, tarefa.Itens.Count);
        Assert.AreEqual(0, tarefa.PercentualConcluido);
    }

    #endregion
}
