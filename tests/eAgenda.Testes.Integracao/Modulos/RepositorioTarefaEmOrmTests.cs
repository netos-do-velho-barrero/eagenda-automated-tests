using eAgenda.Dominio.Modulos.ModuloTarefa;
using eAgenda.Testes.Integracao.Compartilhado.Orm;
using FizzWare.NBuilder;

namespace eAgenda.Testes.Integracao.Modulos.ModuloTarefa;

[TestClass]
public class RepositorioTarefaEmOrmTests : RepositorioBaseEmOrmTests
{
    #region Testes de Cadastro (Create)

    [TestMethod]
    public void Cadastrar_DevePersistirTarefaNoBanco()
    {
        // Arranjo
        Tarefa novaTarefa = Builder<Tarefa>.CreateNew()
            .With(t => t.Titulo = "Desenvolver Testes de Integração")
            .With(t => t.Prioridade = PrioridadeTarefa.Alta)
            .Build();

        // Ação
        repositorioTarefa.Cadastrar(novaTarefa);

        // Asserção
        Tarefa? tarefaEncontrada = repositorioTarefa.SelecionarPorId(novaTarefa.Id);

        Assert.IsNotNull(tarefaEncontrada);
        Assert.AreEqual(novaTarefa.Titulo, tarefaEncontrada.Titulo);
        Assert.AreEqual(novaTarefa.Prioridade, tarefaEncontrada.Prioridade);
    }

    #endregion

    #region Testes de Edição (Update)

    [TestMethod]
    public void Editar_DeveAtualizarDadosDaTarefa()
    {
        // Arranjo
        Tarefa tarefaOriginal = Builder<Tarefa>.CreateNew().Persist();

        Tarefa tarefaAtualizada = Builder<Tarefa>.CreateNew()
            .With(t => t.Titulo = "Título Atualizado")
            .With(t => t.Prioridade = PrioridadeTarefa.Baixa)
            .Build();

        // Ação
        bool conseguiuEditar = repositorioTarefa.Editar(tarefaOriginal.Id, tarefaAtualizada);

        // Asserção
        Assert.IsTrue(conseguiuEditar);

        Tarefa? tarefaBuscada = repositorioTarefa.SelecionarPorId(tarefaOriginal.Id);
        Assert.IsNotNull(tarefaBuscada);
        Assert.AreEqual("Título Atualizado", tarefaBuscada.Titulo);
        Assert.AreEqual(PrioridadeTarefa.Baixa, tarefaBuscada.Prioridade);
    }

    #endregion

    #region Testes de Exclusão (Delete)

    [TestMethod]
    public void Excluir_DeveRemoverTarefaDoBanco()
    {
        // Arranjo
        Tarefa tarefa = Builder<Tarefa>.CreateNew().Persist();

        // Ação
        bool conseguiuExcluir = repositorioTarefa.Excluir(tarefa.Id);

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
        Assert.IsNull(repositorioTarefa.SelecionarPorId(tarefa.Id));
    }

    #endregion

    #region Testes de Seleção e Ordenação (Read)

    [TestMethod]
    public void SelecionarPorId_QuandoIdExiste_DeveRetornarTarefaCorrespondente()
    {
        // Arranjo
        Tarefa tarefaPersistida = Builder<Tarefa>.CreateNew().Persist();

        // Ação
        Tarefa? resultado = repositorioTarefa.SelecionarPorId(tarefaPersistida.Id);

        // Asserção
        Assert.IsNotNull(resultado);
        Assert.AreEqual(tarefaPersistida.Id, resultado.Id);
    }

    [TestMethod]
    public void SelecionarPorId_QuandoIdNaoExiste_DeveRetornarNulo()
    {
        // Arranjo
        Guid idInexistente = Guid.NewGuid();

        // Ação
        Tarefa? resultado = repositorioTarefa.SelecionarPorId(idInexistente);

        // Asserção
        Assert.IsNull(resultado);
    }

    [TestMethod]
    public void SelecionarTodos_DeveOrdenarPorPrioridadeDecrescenteDataEText()
    {
        // Arranjo (Criando 3 tarefas com diferentes prioridades)
        Tarefa t1 = Builder<Tarefa>.CreateNew()
            .With(t => t.Prioridade = PrioridadeTarefa.Baixa)
            .With(t => t.Titulo = "Tarefa C")
            .Persist();

        Tarefa t2 = Builder<Tarefa>.CreateNew()
            .With(t => t.Prioridade = PrioridadeTarefa.Alta)
            .With(t => t.Titulo = "Tarefa A")
            .Persist();

        Tarefa t3 = Builder<Tarefa>.CreateNew()
            .With(t => t.Prioridade = PrioridadeTarefa.Normal)
            .With(t => t.Titulo = "Tarefa B")
            .Persist();

        // Ação
        List<Tarefa> resultado = repositorioTarefa.SelecionarTodos();

        // Asserção (Deve retornar ordenado por Alta -> Normal -> Baixa)
        Assert.HasCount(3, resultado);
        Assert.AreEqual(PrioridadeTarefa.Alta, resultado[0].Prioridade);
        Assert.AreEqual(PrioridadeTarefa.Normal, resultado[1].Prioridade);
        Assert.AreEqual(PrioridadeTarefa.Baixa, resultado[2].Prioridade);
    }

    #endregion
}
