using eAgenda.Aplicacao.Modulos.ModuloTarefa;
using eAgenda.Dominio.Modulos.ModuloTarefa;
using FluentResults;
using Moq;

namespace eAgenda.Testes.Unidade.Modulos.ModuloItemTarefa;

[TestClass]
public sealed class ServicoItemTarefaTests
{
    private Mock<IRepositorioTarefa> repositorioTarefaMock = null!;
    private ServicoTarefa servicoTarefa = null!;

    [TestInitialize]
    public void Setup()
    {
        repositorioTarefaMock = new Mock<IRepositorioTarefa>();

        servicoTarefa = new ServicoTarefa(
            repositorioTarefaMock.Object
        );
    }

    #region --- CENÁRIOS POSITIVOS ---

    [TestMethod]
    public void AdicionarItem_ComDadosValidos_DeveAdicionarEAtualizarTarefa()
    {
        // CT-ITT-001 [POSITIVO]
        // Arrange
        Guid idTarefa = Guid.NewGuid();
        Tarefa tarefa = new Tarefa("Desenvolver testes", PrioridadeTarefa.Alta);
        typeof(Tarefa).GetProperty(nameof(Tarefa.Id))?.SetValue(tarefa, idTarefa);

        AdicionarItemTarefaDto dto = new AdicionarItemTarefaDto(idTarefa, "Criar classe de testes de unidade");

        repositorioTarefaMock.Setup(r => r.SelecionarPorId(idTarefa)).Returns(tarefa);

        // Act
        Result resultado = servicoTarefa.AdicionarItem(dto);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.AreEqual(1, tarefa.Itens.Count);
        repositorioTarefaMock.Verify(r => r.Editar(idTarefa, It.IsAny<Tarefa>()), Times.Once);
    }

    [TestMethod]
    public void AlterarConclusaoItem_ParaConcluido_DeveAtualizarPercentualEPersistir()
    {
        // CT-ITT-006 / CT-ITT-007 [POSITIVO]
        // Arrange
        Guid idTarefa = Guid.NewGuid();
        Tarefa tarefa = new Tarefa("Projeto eAgenda", PrioridadeTarefa.Alta);
        typeof(Tarefa).GetProperty(nameof(Tarefa.Id))?.SetValue(tarefa, idTarefa);

        ItemTarefa item1 = new ItemTarefa("Item 1");
        ItemTarefa item2 = new ItemTarefa("Item 2");
        tarefa.AdicionarItem(item1);
        tarefa.AdicionarItem(item2);

        AlterarConclusaoItemTarefaDto dto = new AlterarConclusaoItemTarefaDto(idTarefa, item1.Id, true);

        repositorioTarefaMock.Setup(r => r.SelecionarPorId(idTarefa)).Returns(tarefa);

        // Act
        Result resultado = servicoTarefa.AlterarConclusaoItem(dto);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.AreEqual(50, tarefa.PercentualConcluido);
        repositorioTarefaMock.Verify(r => r.Editar(idTarefa, It.IsAny<Tarefa>()), Times.Once);
    }

    [TestMethod]
    public void AlterarConclusaoItem_ParaPendente_DeveReduzirPercentualEPersistir()
    {
        // CT-ITT-008 [POSITIVO]
        // Arrange
        Guid idTarefa = Guid.NewGuid();
        Tarefa tarefa = new Tarefa("Refatorar código", PrioridadeTarefa.Baixa);
        typeof(Tarefa).GetProperty(nameof(Tarefa.Id))?.SetValue(tarefa, idTarefa);

        ItemTarefa item = new ItemTarefa("Item Concluído");
        tarefa.AdicionarItem(item);
        tarefa.AlterarConclusaoItem(item.Id, true);

        AlterarConclusaoItemTarefaDto dto = new AlterarConclusaoItemTarefaDto(idTarefa, item.Id, false);

        repositorioTarefaMock.Setup(r => r.SelecionarPorId(idTarefa)).Returns(tarefa);

        // Act
        Result resultado = servicoTarefa.AlterarConclusaoItem(dto);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.AreEqual(0, tarefa.PercentualConcluido);
        repositorioTarefaMock.Verify(r => r.Editar(idTarefa, It.IsAny<Tarefa>()), Times.Once);
    }

    [TestMethod]
    public void RemoverItem_QuandoItemExiste_DeveRemoverERecalcularPercentual()
    {
        // CT-ITT-009 / CT-ITT-010 [POSITIVO]
        // Arrange
        Guid idTarefa = Guid.NewGuid();
        Tarefa tarefa = new Tarefa("Limpeza de Banco", PrioridadeTarefa.Normal);
        typeof(Tarefa).GetProperty(nameof(Tarefa.Id))?.SetValue(tarefa, idTarefa);

        ItemTarefa item = new ItemTarefa("Item a remover");
        tarefa.AdicionarItem(item);

        RemoverItemTarefaDto dto = new RemoverItemTarefaDto(idTarefa, item.Id);

        repositorioTarefaMock.Setup(r => r.SelecionarPorId(idTarefa)).Returns(tarefa);

        // Act
        Result resultado = servicoTarefa.RemoverItem(dto);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.AreEqual(0, tarefa.Itens.Count);
        Assert.AreEqual(0, tarefa.PercentualConcluido);
        repositorioTarefaMock.Verify(r => r.Editar(idTarefa, It.IsAny<Tarefa>()), Times.Once);
    }

    #endregion

    #region --- CENÁRIOS NEGATIVOS ---

    [TestMethod]
    public void AdicionarItem_ComTituloAbaixoDoMinimo_DeveRetornarFalha()
    {
        // CT-ITT-003 [NEGATIVO]
        // Arrange
        Guid idTarefa = Guid.NewGuid();
        Tarefa tarefa = new Tarefa("Nova Tarefa", PrioridadeTarefa.Normal);
        typeof(Tarefa).GetProperty(nameof(Tarefa.Id))?.SetValue(tarefa, idTarefa);

        AdicionarItemTarefaDto dto = new AdicionarItemTarefaDto(idTarefa, "A");

        repositorioTarefaMock.Setup(r => r.SelecionarPorId(idTarefa)).Returns(tarefa);

        // Act
        Result resultado = servicoTarefa.AdicionarItem(dto);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioTarefaMock.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Tarefa>()), Times.Never);
    }

    [TestMethod]
    public void AdicionarItem_ComTituloAcimaDoMaximo_DeveRetornarFalha()
    {
        // CT-ITT-004 [NEGATIVO]
        // Arrange
        Guid idTarefa = Guid.NewGuid();
        Tarefa tarefa = new Tarefa("Nova Tarefa", PrioridadeTarefa.Normal);
        typeof(Tarefa).GetProperty(nameof(Tarefa.Id))?.SetValue(tarefa, idTarefa);

        AdicionarItemTarefaDto dto = new AdicionarItemTarefaDto(idTarefa, new string('A', 101));

        repositorioTarefaMock.Setup(r => r.SelecionarPorId(idTarefa)).Returns(tarefa);

        // Act
        Result resultado = servicoTarefa.AdicionarItem(dto);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioTarefaMock.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Tarefa>()), Times.Never);
    }

    [TestMethod]
    public void AdicionarItem_QuandoTarefaNaoExiste_DeveRetornarFalha()
    {
        // CT-ITT-005 [NEGATIVO]
        // Arrange
        Guid idTarefaInexistente = Guid.NewGuid();
        AdicionarItemTarefaDto dto = new AdicionarItemTarefaDto(idTarefaInexistente, "Item Válido");

        repositorioTarefaMock.Setup(r => r.SelecionarPorId(idTarefaInexistente)).Returns((Tarefa?)null);

        // Act
        Result resultado = servicoTarefa.AdicionarItem(dto);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.Contains("Tarefa não encontrada.", resultado.Errors.Single().Message);
        repositorioTarefaMock.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Tarefa>()), Times.Never);
    }

    [TestMethod]
    public void AlterarConclusaoItem_QuandoItemNaoExiste_DeveRetornarFalha()
    {
        // Arrange
        Guid idTarefa = Guid.NewGuid();
        Tarefa tarefa = new Tarefa("Tarefa Exemplo", PrioridadeTarefa.Normal);
        typeof(Tarefa).GetProperty(nameof(Tarefa.Id))?.SetValue(tarefa, idTarefa);

        AlterarConclusaoItemTarefaDto dto = new AlterarConclusaoItemTarefaDto(idTarefa, Guid.NewGuid(), true);

        repositorioTarefaMock.Setup(r => r.SelecionarPorId(idTarefa)).Returns(tarefa);

        // Act
        Result resultado = servicoTarefa.AlterarConclusaoItem(dto);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.Contains("Item de tarefa não encontrado.", resultado.Errors.Single().Message);
        repositorioTarefaMock.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Tarefa>()), Times.Never);
    }

    [TestMethod]
    public void RemoverItem_QuandoItemNaoExiste_DeveRetornarFalha()
    {
        // Arrange
        Guid idTarefa = Guid.NewGuid();
        Tarefa tarefa = new Tarefa("Tarefa Exemplo", PrioridadeTarefa.Normal);
        typeof(Tarefa).GetProperty(nameof(Tarefa.Id))?.SetValue(tarefa, idTarefa);

        RemoverItemTarefaDto dto = new RemoverItemTarefaDto(idTarefa, Guid.NewGuid());

        repositorioTarefaMock.Setup(r => r.SelecionarPorId(idTarefa)).Returns(tarefa);

        // Act
        Result resultado = servicoTarefa.RemoverItem(dto);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.Contains("Item de tarefa não encontrado.", resultado.Errors.Single().Message);
        repositorioTarefaMock.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Tarefa>()), Times.Never);
    }

    #endregion
}
