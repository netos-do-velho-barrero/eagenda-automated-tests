using FizzWare.NBuilder;
using eAgenda.Dominio.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloContato;
using eAgenda.Dominio.Modulos.ModuloDespesa;
// using eAgenda.Dominio.Modulos.ModuloItensTarefa;
using eAgenda.Dominio.Modulos.ModuloTarefa;
using eAgenda.Infra.Compartilhado.Orm;
using eAgenda.Infra.Modulos.ModuloCategoria;
using eAgenda.Infra.Modulos.ModuloCompromisso;
using eAgenda.Infra.Modulos.ModuloContato;
using eAgenda.Infra.Modulos.ModuloDespesa;
// using eAgenda.Infra.Modulos.ModuloItensTarefa;
using eAgenda.Infra.Modulos.ModuloTarefa;
using Microsoft.EntityFrameworkCore;

namespace eAgenda.Testes.Integracao.Compartilhado.Orm;

public abstract class RepositorioBaseEmOrmTests
{
    protected EAgendaDbContext dbContext = null!;

    protected RepositorioCategoriaEmOrm repositorioCategoria = null!;
    protected RepositorioCompromissoEmOrm repositorioCompromisso = null!;
    protected RepositorioContatoEmOrm repositorioContato = null!;
    protected RepositorioDespesaEmOrm repositorioDespesa = null!;
    // protected RepositorioItensTarefaEmOrm repositorioItensTarefa = null!;
    protected RepositorioTarefaEmOrm repositorioTarefa = null!;

    // Hooks / Ganchos
    [TestInitialize]
    public void InicializarContexto()
    {
        dbContext = CriarDbContext(Guid.NewGuid());

        // Categoria
        repositorioCategoria = new RepositorioCategoriaEmOrm(dbContext);

        BuilderSetup.SetCreatePersistenceMethod<Categoria>(
            repositorioCategoria.Cadastrar);

        BuilderSetup.SetCreatePersistenceMethod<IList<Categoria>>((categorias) =>
        {
            foreach (Categoria categoria in categorias)
                repositorioCategoria.Cadastrar(categoria);
        });

        // Compromisso
        repositorioCompromisso = new RepositorioCompromissoEmOrm(dbContext);

        BuilderSetup.SetCreatePersistenceMethod<Compromisso>(
            repositorioCompromisso.Cadastrar);

        BuilderSetup.SetCreatePersistenceMethod<IList<Compromisso>>((compromissos) =>
        {
            foreach (Compromisso compromisso in compromissos)
                repositorioCompromisso.Cadastrar(compromisso);
        });

        // Contato
        repositorioContato = new RepositorioContatoEmOrm(dbContext);

        BuilderSetup.SetCreatePersistenceMethod<Contato>(
            repositorioContato.Cadastrar);

        BuilderSetup.SetCreatePersistenceMethod<IList<Contato>>((contatos) =>
        {
            foreach (Contato contato in contatos)
                repositorioContato.Cadastrar(contato);
        });

        // Despesa
        repositorioDespesa = new RepositorioDespesaEmOrm(dbContext);

        BuilderSetup.SetCreatePersistenceMethod<Despesa>(
            repositorioDespesa.Cadastrar);

        BuilderSetup.SetCreatePersistenceMethod<IList<Despesa>>((despesas) =>
        {
            foreach (Despesa despesa in despesas)
                repositorioDespesa.Cadastrar(despesa);
        });

        // ItensTarefa
        // repositorioItensTarefa = new RepositorioItensTarefaEmOrm(dbContext);

        // BuilderSetup.SetCreatePersistenceMethod<ItensTarefa>(
        //     repositorioItensTarefa.Cadastrar);

        // BuilderSetup.SetCreatePersistenceMethod<IList<ItensTarefa>>((itensTarefa) =>
        // {
        //     foreach (ItensTarefa item in itensTarefa)
        //         repositorioItensTarefa.Cadastrar(item);
        // });

        // Tarefa
        repositorioTarefa = new RepositorioTarefaEmOrm(dbContext);

        BuilderSetup.SetCreatePersistenceMethod<Tarefa>(
            repositorioTarefa.Cadastrar);

        BuilderSetup.SetCreatePersistenceMethod<IList<Tarefa>>((tarefas) =>
        {
            foreach (Tarefa tarefa in tarefas)
                repositorioTarefa.Cadastrar(tarefa);
        });
    }

    [TestCleanup]
    public void DescartarContexto()
    {
        dbContext.Dispose();
    }

    private static EAgendaDbContext CriarDbContext(Guid userId)
    {
        DbContextOptions<EAgendaDbContext> options =
            new DbContextOptionsBuilder<EAgendaDbContext>()
                .UseInMemoryDatabase($"integracao-{Guid.NewGuid():N}")
                .Options;

        return new EAgendaDbContext(
            options,
            new ProvedorDeUsuarioFake(userId));
    }
}
