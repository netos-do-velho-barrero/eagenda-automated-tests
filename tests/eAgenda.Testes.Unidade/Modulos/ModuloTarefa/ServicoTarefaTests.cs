using eAgenda.Aplicacao.Modulos.ModuloTarefa;
using eAgenda.Dominio.Modulos.ModuloTarefa;
using FluentResults;
using Moq;

namespace eAgenda.Testes.Aplicacao.Modulos.ModuloTarefa;

[TestClass]
public sealed class ServicoTarefaTests
{
    private Mock<IRepositorioTarefa> _repositorioMock = null!;
    private ServicoTarefa _servico = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _repositorioMock = new Mock<IRepositorioTarefa>();
        _servico = new ServicoTarefa(_repositorioMock.Object);
    }

    #region Testes de Cadastro

    [TestMethod]
    public void Cadastrar_ComDadosValidos_DeveRetornarSucesso()
    {
        // Arranjo
        CadastrarTarefaDto dto = new("Nova Tarefa", PrioridadeTarefa.Alta);

        // Ação
        Result resultado = _servico.Cadastrar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsSuccess);
        _repositorioMock.Verify(r => r.Cadastrar(It.IsAny<Tarefa>()), Times.Once);
    }

    [TestMethod]
    public void Cadastrar_ComTituloInvalido_DeveRetornarFalha()
    {
        // Arranjo (Título com menos de 2 caracteres)
        CadastrarTarefaDto dto = new("A", PrioridadeTarefa.Alta);

        // Ação
        Result resultado = _servico.Cadastrar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("O campo \"Título\" deve conter entre 2 e 100 caracteres.", resultado.Errors.First().Message);
        _repositorioMock.Verify(r => r.Cadastrar(It.IsAny<Tarefa>()), Times.Never);
    }

    #endregion

    #region Testes de Edição e Exclusão

    [TestMethod]
    public void Editar_QuandoTarefaExiste_DeveAtualizarComSucesso()
    {
        // Arranjo
        Tarefa tarefaExistente = new("Tarefa Original", PrioridadeTarefa.Baixa);
        _repositorioMock.Setup(r => r.SelecionarPorId(tarefaExistente.Id)).Returns(tarefaExistente);

        EditarTarefaDto dto = new(tarefaExistente.Id, "Tarefa Editada", PrioridadeTarefa.Alta);

        // Ação
        Result resultado = _servico.Editar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsSuccess);
        _repositorioMock.Verify(r => r.Editar(tarefaExistente.Id, It.Is<Tarefa>(t => t.Titulo == "Tarefa Editada")), Times.Once);
    }

    [TestMethod]
    public void Editar_QuandoTarefaNaoExiste_DeveRetornarFalha()
    {
        // Arranjo
        Guid idInexistente = Guid.NewGuid();
        EditarTarefaDto dto = new(idInexistente, "Título Editado", PrioridadeTarefa.Normal);

        _repositorioMock.Setup(r => r.SelecionarPorId(idInexistente)).Returns((Tarefa?)null);

        // Ação
        Result resultado = _servico.Editar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Tarefa não encontrada.", resultado.Errors.First().Message);
        _repositorioMock.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Tarefa>()), Times.Never);
    }

    [TestMethod]
    public void Excluir_QuandoTarefaExiste_DeveRemoverComSucesso()
    {
        // Arranjo
        Tarefa tarefaExistente = new("Tarefa para Remover", PrioridadeTarefa.Normal);
        _repositorioMock.Setup(r => r.SelecionarPorId(tarefaExistente.Id)).Returns(tarefaExistente);

        // Ação
        Result resultado = _servico.Excluir(tarefaExistente.Id);

        // Asserção
        Assert.IsTrue(resultado.IsSuccess);
        _repositorioMock.Verify(r => r.Excluir(tarefaExistente.Id), Times.Once);
    }

    #endregion

    #region Testes de Conclusão Manual e Seleção com Filtros

    [TestMethod]
    public void AlterarConclusao_EmTarefaSemItens_DeveConcluirComSucesso()
    {
        // Arranjo
        Tarefa tarefa = new("Tarefa Sem Itens", PrioridadeTarefa.Baixa);
        _repositorioMock.Setup(r => r.SelecionarPorId(tarefa.Id)).Returns(tarefa);

        AlterarConclusaoTarefaDto dto = new(tarefa.Id, Concluida: true);

        // Ação
        Result resultado = _servico.AlterarConclusao(dto);

        // Asserção
        Assert.IsTrue(resultado.IsSuccess);
        Assert.IsTrue(tarefa.Concluida);
        Assert.AreEqual(100, tarefa.PercentualConcluido);
        _repositorioMock.Verify(r => r.Editar(tarefa.Id, tarefa), Times.Once);
    }

    [TestMethod]
    public void SelecionarTodos_ComFiltroPendentes_DeveFiltrarSomenteNaoConcluidas()
    {
        // Arranjo
        Tarefa t1 = new("Pendente", PrioridadeTarefa.Normal) { Concluida = false };
        Tarefa t2 = new("Concluída", PrioridadeTarefa.Baixa) { Concluida = true };

        _repositorioMock.Setup(r => r.SelecionarTodos()).Returns([t1, t2]);

        // Ação
        List<ListarTarefasDto> resultado = _servico.SelecionarTodos("Pendentes");

        // Asserção
        Assert.HasCount(1, resultado);
        Assert.AreEqual("Pendente", resultado.First().Titulo);
    }

    #endregion
}
