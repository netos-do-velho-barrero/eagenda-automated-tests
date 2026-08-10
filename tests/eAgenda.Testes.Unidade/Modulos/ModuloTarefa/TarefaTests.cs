using eAgenda.Dominio.Modulos.ModuloTarefa;

namespace eAgenda.Testes.Unidade.Modulos.ModuloTarefa;

[TestClass]
public sealed class TarefaTests
{
    #region Testes de Validação da Tarefa e Itens

    [TestMethod]
    public void Validar_ComDadosValidos_DeveRetornarListaVazia()
    {
        // Arranjo
        Tarefa tarefa = new Tarefa("Desenvolver testes unitários", PrioridadeTarefa.Alta);

        // Ação
        List<string> erros = tarefa.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow(" ")]
    [DataRow("A")] // Menos de 2 caracteres
    public void Validar_ComTituloInvalido_DeveRetornarErro(string tituloInvalido)
    {
        // Arranjo
        Tarefa tarefa = new Tarefa(tituloInvalido, PrioridadeTarefa.Normal);

        // Ação
        List<string> erros = tarefa.Validar();

        // Asserção
        Assert.IsTrue(erros.Contains("O campo \"Título\" deve conter entre 2 e 100 caracteres."));
    }

    [TestMethod]
    public void Validar_ComTituloAcimaDoLimite_DeveRetornarErro()
    {
        // Arranjo
        string tituloMaisDe100Caracteres = new('a', 101);
        Tarefa tarefa = new Tarefa(tituloMaisDe100Caracteres, PrioridadeTarefa.Baixa);

        // Ação
        List<string> erros = tarefa.Validar();

        // Asserção
        Assert.IsTrue(erros.Contains("O campo \"Título\" deve conter entre 2 e 100 caracteres."));
    }

    [TestMethod]
    public void Validar_ComItemInvalido_DeveRetornarErroDoItem()
    {
        // Arranjo
        Tarefa tarefa = new Tarefa("Planejar Sprint", PrioridadeTarefa.Alta);
        ItemTarefa itemInvalido = new ItemTarefa("A"); // Menos de 2 caracteres

        tarefa.AdicionarItem(itemInvalido);

        // Ação
        List<string> erros = tarefa.Validar();

        // Asserção
        Assert.IsTrue(erros.Contains("O campo \"Título\" deve conter entre 2 e 100 caracteres."));
    }

    #endregion

    #region Testes de Lógica de Recálculo de Conclusão (Com Itens)

    [TestMethod]
    public void AdicionarItem_DeveRecalcularPercentualEStatus()
    {
        // Arranjo
        Tarefa tarefa = new Tarefa("Refatorar Código", PrioridadeTarefa.Normal);
        ItemTarefa item1 = new ItemTarefa("Criar Interfaces");
        ItemTarefa item2 = new ItemTarefa("Implementar Repositórios");

        // Ação
        tarefa.AdicionarItem(item1);
        tarefa.AdicionarItem(item2);

        // Asserção (0 de 2 concluídos = 0%)
        Assert.AreEqual(0, tarefa.PercentualConcluido);
        Assert.IsFalse(tarefa.Concluida);
        Assert.IsNull(tarefa.DataConclusao);
    }

    [TestMethod]
    public void AlterarConclusaoItem_ParaUmDeDoisItens_DeveCalcular50PorCento()
    {
        // Arranjo
        Tarefa tarefa = new Tarefa("Módulo de Tarefas", PrioridadeTarefa.Alta);
        ItemTarefa item1 = new ItemTarefa("Item 1");
        ItemTarefa item2 = new ItemTarefa("Item 2");

        tarefa.AdicionarItem(item1);
        tarefa.AdicionarItem(item2);

        // Ação
        tarefa.AlterarConclusaoItem(item1.Id, true);

        // Asserção
        Assert.AreEqual(50, tarefa.PercentualConcluido);
        Assert.IsFalse(tarefa.Concluida);
        Assert.IsNull(tarefa.DataConclusao);
    }

    [TestMethod]
    public void AlterarConclusaoItem_ParaTodosOsItens_DeveConcluirTarefaEAtribuirData()
    {
        // Arranjo
        Tarefa tarefa = new Tarefa("Módulo de Tarefas", PrioridadeTarefa.Alta);
        ItemTarefa item1 = new ItemTarefa("Item 1");
        ItemTarefa item2 = new ItemTarefa("Item 2");

        tarefa.AdicionarItem(item1);
        tarefa.AdicionarItem(item2);

        // Ação
        tarefa.AlterarConclusaoItem(item1.Id, true);
        tarefa.AlterarConclusaoItem(item2.Id, true);

        // Asserção
        Assert.AreEqual(100, tarefa.PercentualConcluido);
        Assert.IsTrue(tarefa.Concluida);
        Assert.AreEqual(DateTime.Today, tarefa.DataConclusao);
    }

    [TestMethod]
    public void AlterarConclusaoItem_Arredondamento_DeveCalcular33PorCentoParaUmDeTresItens()
    {
        // Arranjo (1 de 3 = 33.333...% -> Arredonda para 33%)
        Tarefa tarefa = new Tarefa("Arredondamento Teste", PrioridadeTarefa.Baixa);
        ItemTarefa item1 = new ItemTarefa("Item A");
        ItemTarefa item2 = new ItemTarefa("Item B");
        ItemTarefa item3 = new ItemTarefa("Item C");

        tarefa.AdicionarItem(item1);
        tarefa.AdicionarItem(item2);
        tarefa.AdicionarItem(item3);

        // Ação
        tarefa.AlterarConclusaoItem(item1.Id, true);

        // Asserção
        Assert.AreEqual(33, tarefa.PercentualConcluido);
        Assert.IsFalse(tarefa.Concluida);
    }

    [TestMethod]
    public void RemoverItem_DeveRecalcularPercentual()
    {
        // Arranjo
        Tarefa tarefa = new Tarefa("Testar Remoção", PrioridadeTarefa.Normal);
        ItemTarefa item1 = new ItemTarefa("Item A") { Concluido = true };
        ItemTarefa item2 = new ItemTarefa("Item B") { Concluido = false };

        tarefa.AdicionarItem(item1);
        tarefa.AdicionarItem(item2); // 1 de 2 = 50%

        // Ação: Remove o item não concluído
        bool conseguiuRemover = tarefa.RemoverItem(item2.Id);

        // Asserção (Agora 1 de 1 concluído = 100%)
        Assert.IsTrue(conseguiuRemover);
        Assert.AreEqual(100, tarefa.PercentualConcluido);
        Assert.IsTrue(tarefa.Concluida);
    }

    #endregion

    #region Testes de Conclusão Manual (Sem Itens)

    [TestMethod]
    public void AlterarConclusaoManual_EmTarefaSemItens_DevePermitirConcluir()
    {
        // Arranjo
        Tarefa tarefa = new Tarefa("Tarefa Simples", PrioridadeTarefa.Baixa);

        // Ação
        bool alterou = tarefa.AlterarConclusaoManual(true);

        // Asserção
        Assert.IsTrue(alterou);
        Assert.AreEqual(100, tarefa.PercentualConcluido);
        Assert.IsTrue(tarefa.Concluida);
        Assert.AreEqual(DateTime.Today, tarefa.DataConclusao);
    }

    [TestMethod]
    public void AlterarConclusaoManual_EmTarefaComItens_DeveRecusar()
    {
        // Arranjo
        Tarefa tarefa = new Tarefa("Tarefa Com Itens", PrioridadeTarefa.Normal);
        tarefa.AdicionarItem(new ItemTarefa("Subitem 1"));

        // Ação: Tentativa de forçar conclusão manual
        bool alterou = tarefa.AlterarConclusaoManual(true);

        // Asserção
        Assert.IsFalse(alterou);
        Assert.AreEqual(0, tarefa.PercentualConcluido);
        Assert.IsFalse(tarefa.Concluida);
    }

    #endregion
}
