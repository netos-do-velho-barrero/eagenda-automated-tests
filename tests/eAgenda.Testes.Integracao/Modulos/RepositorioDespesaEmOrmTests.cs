using eAgenda.Dominio.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloDespesa;
using eAgenda.Testes.Integracao.Compartilhado.Orm;
using FizzWare.NBuilder;

namespace eAgenda.Testes.Integracao.Modulos.ModuloDespesa;

[TestClass]
public sealed class RepositorioDespesaEmOrmTests : RepositorioBaseEmOrmTests
{
    #region --- CENÁRIOS POSITIVOS ---

    [TestMethod]
    public void Cadastrar_ComDadosValidos_DevePersistirComSucesso()
    {
        // CT-DES-001: Cadastrar despesa com dados válidos [POSITIVO]
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        Despesa despesa = Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = "Almoço de negócios")
            .With(d => d.Valor = 50.00m)
            .With(d => d.DataOcorrencia = DateTime.Now)
            .With(d => d.FormaPagamento = FormaPagamento.AVista)
            .With(d => d.Categorias = [categoria])
            .Build();

        // Ação
        repositorioDespesa.Cadastrar(despesa);
        dbContext.ChangeTracker.Clear();

        Despesa? despesaSelecionada = repositorioDespesa.SelecionarPorId(despesa.Id);

        // Asserção
        Assert.IsNotNull(despesaSelecionada);
        Assert.AreEqual("Almoço de negócios", despesaSelecionada.Descricao);
        Assert.AreEqual(50.00m, despesaSelecionada.Valor);
        Assert.AreEqual(FormaPagamento.AVista, despesaSelecionada.FormaPagamento);
    }

    [TestMethod]
    public void Cadastrar_ComDescricaoNoLimiteMaximo_DevePersistirComSucesso()
    {
        // CT-DES-006: Cadastrar despesa com descrição no limite máximo (100 caracteres) [POSITIVO]
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Geral")
            .Persist();

        string descricaoComCemCaracteres = new('A', 100);

        Despesa despesa = Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = descricaoComCemCaracteres)
            .With(d => d.Valor = 100.00m)
            .With(d => d.Categorias = [categoria])
            .Build();

        // Ação
        repositorioDespesa.Cadastrar(despesa);
        dbContext.ChangeTracker.Clear();

        Despesa? despesaSelecionada = repositorioDespesa.SelecionarPorId(despesa.Id);

        // Asserção
        Assert.IsNotNull(despesaSelecionada);
        Assert.HasCount(100, despesaSelecionada.Descricao);
    }

    [TestMethod]
    public void Editar_ComDadosValidos_DeveAtualizarRegistroComSucesso()
    {
        // CT-DES-008: Editar despesa com dados válidos [POSITIVO]
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        Despesa despesa = Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = "Almoço")
            .With(d => d.Valor = 50.00m)
            .With(d => d.FormaPagamento = FormaPagamento.AVista)
            .With(d => d.Categorias = [categoria])
            .Persist();

        Despesa despesaAtualizada = Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = "Almoço de Negócios")
            .With(d => d.Valor = 150.00m)
            .With(d => d.FormaPagamento = FormaPagamento.Credito)
            .With(d => d.Categorias = [categoria])
            .Build();

        // Ação
        bool conseguiuEditar = repositorioDespesa.Editar(despesa.Id, despesaAtualizada);
        dbContext.ChangeTracker.Clear();

        Despesa? despesaSelecionada = repositorioDespesa.SelecionarPorId(despesa.Id);

        // Asserção
        Assert.IsTrue(conseguiuEditar);
        Assert.IsNotNull(despesaSelecionada);
        Assert.AreEqual("Almoço de Negócios", despesaSelecionada.Descricao);
        Assert.AreEqual(150.00m, despesaSelecionada.Valor);
        Assert.AreEqual(FormaPagamento.Credito, despesaSelecionada.FormaPagamento);
    }

    [TestMethod]
    public void SelecionarPorId_DeveCarregarCategoriasVinculadas()
    {
        // CT-DES-010: Visualizar detalhes da despesa com categorias vinculadas [POSITIVO]
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        Despesa despesa = Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = "Jantar")
            .With(d => d.Categorias = [categoria])
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        Despesa? despesaSelecionada = repositorioDespesa.SelecionarPorId(despesa.Id);

        // Asserção
        Assert.IsNotNull(despesaSelecionada);
        Assert.HasCount(1, despesaSelecionada.Categorias);
        Assert.AreEqual(categoria.Id, despesaSelecionada.Categorias[0].Id);
    }

    [TestMethod]
    public void SelecionarTodos_DeveCarregarTodosOsRegistros()
    {
        // CT-DES-011: Listar todas as despesas cadastradas [POSITIVO]
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Geral")
            .Persist();

        Builder<Despesa>
            .CreateListOfSize(3)
            .All()
            .With(d => d.Categorias = [categoria])
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação / Asserção
        Assert.HasCount(3, repositorioDespesa.SelecionarTodos());
    }

    [TestMethod]
    public void Excluir_DespesaExistente_DeveRemoverComSucesso()
    {
        // CT-DES-012: Excluir despesa cadastrada [POSITIVO]
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        Despesa despesa = Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = "Lanche")
            .With(d => d.Categorias = [categoria])
            .Persist();

        // Ação
        bool conseguiuExcluir = repositorioDespesa.Excluir(despesa.Id);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
        Assert.IsNull(repositorioDespesa.SelecionarPorId(despesa.Id));
    }

    #endregion

    #region --- CENÁRIOS DE INTEGRAÇÃO (COMPORTAMENTO DA INFRAESTRUTURA) ---

    [TestMethod]
    public void Cadastrar_ComMesmaDescricao_DevePermitirAcao()
    {
        // CT-DES-007: Cadastrar despesas com descrições idênticas
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Transporte")
            .Persist();

        Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = "Uber")
            .With(d => d.Categorias = [categoria])
            .Persist();

        Despesa despesaComMesmaDescricao = Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = "Uber")
            .With(d => d.Categorias = [categoria])
            .Build();

        // Ação
        repositorioDespesa.Cadastrar(despesaComMesmaDescricao);
        dbContext.ChangeTracker.Clear();

        List<Despesa> despesasNoBanco = repositorioDespesa.Filtrar(d => d.Descricao == "Uber");

        // Asserção
        Assert.IsGreaterThanOrEqualTo(2, despesasNoBanco.Count);
    }

    [TestMethod]
    public void Excluir_DespesaComCategorias_DeveRemoverDespesaEManterCategorias()
    {
        // CT-DES-013: Excluir despesa e garantir que a categoria vinculada não seja deletada
        // Arranjo
        Categoria categoria = Builder<Categoria>
            .CreateNew()
            .With(c => c.Titulo = "Alimentação")
            .Persist();

        Despesa despesa = Builder<Despesa>
            .CreateNew()
            .With(d => d.Descricao = "Almoço")
            .With(d => d.Categorias = [categoria])
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        bool conseguiuExcluir = repositorioDespesa.Excluir(despesa.Id);
        dbContext.ChangeTracker.Clear();

        Categoria? categoriaPermanecida = repositorioCategoria.SelecionarPorId(categoria.Id);

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
        Assert.IsNull(repositorioDespesa.SelecionarPorId(despesa.Id));
        Assert.IsNotNull(categoriaPermanecida);
    }

    #endregion
}
