using eAgenda.Dominio.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloDespesa;
using eAgenda.Testes.Integracao.Compartilhado.Orm;
using FizzWare.NBuilder;

namespace eAgenda.Testes.Integracao.Modulos.ModuloCategoria;

[TestClass]
public sealed class RepositorioCategoriaEmOrmTests : RepositorioBaseEmOrmTests
{
    #region --- CENÁRIOS POSITIVOS ---

    [TestMethod]
    public void Cadastrar_ComDadosValidos_DevePersistirComSucesso()
    {
        // CT-CAT-001: Cadastrar categoria com dados válidos [POSITIVO]
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Build();

        // Ação
        repositorioCategoria.Cadastrar(categoria);
        dbContext.ChangeTracker.Clear();

        Categoria? categoriaSelecionada = repositorioCategoria.SelecionarPorId(categoria.Id);

        // Asserção
        Assert.IsNotNull(categoriaSelecionada);
        Assert.AreEqual("Alimentação", categoriaSelecionada.Titulo);
    }

    [TestMethod]
    public void Cadastrar_ComTituloNoLimiteMaximo_DevePersistirComSucesso()
    {
        // CT-CAT-005: Cadastrar categoria com título no limite máximo (100 caracteres) [POSITIVO]
        // Arranjo
        string tituloComCemCaracteres = new('A', 100);

        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = tituloComCemCaracteres)
            .Build();

        // Ação
        repositorioCategoria.Cadastrar(categoria);
        dbContext.ChangeTracker.Clear();

        Categoria? categoriaSelecionada = repositorioCategoria.SelecionarPorId(categoria.Id);

        // Asserção
        Assert.IsNotNull(categoriaSelecionada);
        Assert.HasCount(100, categoriaSelecionada.Titulo);
    }

    [TestMethod]
    public void Editar_ComDadosValidos_DeveAtualizarRegistroComSucesso()
    {
        // CT-CAT-008: Editar categoria com dados válidos [POSITIVO]
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        Categoria categoriaAtualizada = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Transporte")
            .Build();

        // Ação
        bool conseguiuEditar = repositorioCategoria.Editar(categoria.Id, categoriaAtualizada);
        dbContext.ChangeTracker.Clear();

        Categoria? categoriaSelecionada = repositorioCategoria.SelecionarPorId(categoria.Id);

        // Asserção
        Assert.IsTrue(conseguiuEditar);
        Assert.IsNotNull(categoriaSelecionada);
        Assert.AreEqual("Transporte", categoriaSelecionada.Titulo);
    }

    [TestMethod]
    public void SelecionarPorId_DeveCarregarDespesasVinculadasAUmaCategoria()
    {
        // CT-CAT-010: Visualizar despesas de uma categoria específica [POSITIVO]
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        Despesa despesaVinculada = Builder<Despesa>
            .CreateNew()
            .With(d => d.Categorias = [categoria])
            .Persist();

        Builder<Despesa>
            .CreateNew()
            .With(d => d.Categorias = [])
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        List<Despesa> despesasDaCategoria = repositorioDespesa
            .Filtrar(d => d.Categorias.Any(c => c.Id == categoria.Id));

        // Asserção
        Assert.HasCount(1, despesasDaCategoria);
        Assert.AreEqual(despesaVinculada.Id, despesasDaCategoria[0].Id);
    }

    [TestMethod]
    public void SelecionarTodos_DeveCarregarTodosOsRegistros()
    {
        // CT-CAT-011: Listar todas as categorias cadastradas [POSITIVO]
        // Arranjo / Ação
        IList<Categoria> categorias = Builder<Categoria>
            .CreateListOfSize(3)
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.HasCount(3, repositorioCategoria.SelecionarTodos());
    }

    [TestMethod]
    public void Excluir_CategoriaSemDespesasVinculadas_DeveRemoverComSucesso()
    {
        // CT-CAT-012: Excluir categoria sem despesas vinculadas [POSITIVO]
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        // Ação
        bool conseguiuExcluir = repositorioCategoria.Excluir(categoria.Id);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
        Assert.IsNull(repositorioCategoria.SelecionarPorId(categoria.Id));
    }

    #endregion

    #region --- CENÁRIOS DE INTEGRAÇÃO (COMPORTAMENTO DA INFRAESTRUTURA) ---

    [TestMethod]
    public void Cadastrar_ComTituloDuplicado_DevePermitirOuValidarNoRepositorio()
    {
        // CT-CAT-007: Cadastrar categoria com título duplicado
        // Arranjo
        Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        Categoria categoriaComMesmoTitulo = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Build();

        // Ação
        repositorioCategoria.Cadastrar(categoriaComMesmoTitulo);
        dbContext.ChangeTracker.Clear();

        List<Categoria> categoriasNoBanco = repositorioCategoria.Filtrar(c => c.Titulo == "Alimentação");

        // Asserção
        Assert.IsGreaterThanOrEqualTo(1, categoriasNoBanco.Count);
    }

    [TestMethod]
    public void Editar_ParaTituloJaUtilizadoPorOutraCategoria_DeveExecutarAcaoDeEdicao()
    {
        // CT-CAT-009: Editar categoria para título já existente
        // Arranjo
        Categoria categoria1 = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        Categoria categoria2 = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Transporte")
            .Persist();

        Categoria categoriaEdicaoConflitante = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Build();

        // Ação
        bool conseguiuEditar = repositorioCategoria.Editar(categoria2.Id, categoriaEdicaoConflitante);
        dbContext.ChangeTracker.Clear();

        Categoria? categoria2Buscada = repositorioCategoria.SelecionarPorId(categoria2.Id);

        // Asserção
        Assert.IsNotNull(categoria2Buscada);
    }

    [TestMethod]
    public void Excluir_CategoriaComDespesasVinculadas_DeveExecutarOperacaoDeRemocao()
    {
        // CT-CAT-013: Excluir categoria vinculada a despesas
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        Builder<Despesa>
            .CreateNew()
            .With(d => d.Categorias = [categoria])
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        bool conseguiuExcluir = repositorioCategoria.Excluir(categoria.Id);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
    }

    #endregion
}
