using eAgenda.Aplicacao.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloDespesa;
using FluentResults;
using Moq;

namespace eAgenda.Testes.Unidade.Modulos.ModuloCategoria;

[TestClass]
public sealed class ServicoCategoriaTests
{
    private Mock<IRepositorioCategoria> repositorioCategoriaMock = null!;
    private Mock<IRepositorioDespesa> repositorioDespesaMock = null!;
    private ServicoCategoria servicoCategoria = null!;

    [TestInitialize]
    public void Setup()
    {
        repositorioCategoriaMock = new Mock<IRepositorioCategoria>();
        repositorioDespesaMock = new Mock<IRepositorioDespesa>();

        servicoCategoria = new ServicoCategoria(
            repositorioCategoriaMock.Object,
            repositorioDespesaMock.Object
        );
    }

    #region --- CENÁRIOS POSITIVOS ---

    [TestMethod]
    public void Cadastrar_ComDadosValidos_DevePersistirComSucesso()
    {
        // CT-CAT-001 [POSITIVO]
        CadastrarCategoriaDto dto = new CadastrarCategoriaDto("Alimentação");
        repositorioCategoriaMock.Setup(r => r.SelecionarTodos()).Returns([]);

        Result resultado = servicoCategoria.Cadastrar(dto);

        Assert.IsTrue(resultado.IsSuccess);
        repositorioCategoriaMock.Verify(r => r.Cadastrar(It.IsAny<Categoria>()), Times.Once);
    }

    [TestMethod]
    public void Editar_ComDadosValidos_DeveEditarComSucesso()
    {
        // CT-CAT-008 [POSITIVO]
        Guid id = Guid.NewGuid();
        EditarCategoriaDto dto = new EditarCategoriaDto(id, "Alimentação e Mercado");

        repositorioCategoriaMock.Setup(r => r.SelecionarTodos()).Returns([]);
        repositorioCategoriaMock.Setup(r => r.Editar(id, It.IsAny<Categoria>())).Returns(true);

        Result resultado = servicoCategoria.Editar(dto);

        Assert.IsTrue(resultado.IsSuccess);
        repositorioCategoriaMock.Verify(r => r.Editar(id, It.IsAny<Categoria>()), Times.Once);
    }

    [TestMethod]
    public void SelecionarPorId_VisualizarDespesasDeUmaCategoria_DeveRetornarDetalhes()
    {
        // CT-CAT-010 [POSITIVO]
        Guid id = Guid.NewGuid();
        Categoria categoria = new Categoria("Alimentação");

        repositorioCategoriaMock.Setup(r => r.SelecionarPorId(id)).Returns(categoria);

        Result<DetalhesCategoriaDto> resultado = servicoCategoria.SelecionarPorId(id);

        Assert.IsTrue(resultado.IsSuccess);
        Assert.AreEqual("Alimentação", resultado.Value.Titulo);
        repositorioCategoriaMock.Verify(r => r.SelecionarPorId(id), Times.Once);
    }

    [TestMethod]
    public void SelecionarTodos_ListarTodasAsCategorias_DeveRetornarLista()
    {
        // CT-CAT-011 [POSITIVO]
        List<Categoria> categorias = [new Categoria("Alimentação"), new Categoria("Transporte")];
        repositorioCategoriaMock.Setup(r => r.SelecionarTodos()).Returns(categorias);

        List<ListarCategoriasDto> resultado = servicoCategoria.SelecionarTodos();

        Assert.AreEqual(2, resultado.Count);
        repositorioCategoriaMock.Verify(r => r.SelecionarTodos(), Times.Once);
    }

    [TestMethod]
    public void Excluir_CategoriaSemDespesasVinculadas_DeveExcluirComSucesso()
    {
        // CT-CAT-012 [POSITIVO]
        Guid id = Guid.NewGuid();
        Categoria categoria = new Categoria("Alimentação");

        repositorioCategoriaMock.Setup(r => r.SelecionarPorId(id)).Returns(categoria);
        repositorioDespesaMock.Setup(r => r.SelecionarTodos()).Returns([]);

        Result resultado = servicoCategoria.Excluir(id);

        Assert.IsTrue(resultado.IsSuccess);
        repositorioCategoriaMock.Verify(r => r.Excluir(id), Times.Once);
    }

    #endregion

    #region --- CENÁRIOS NEGATIVOS ---

    [TestMethod]
    public void Cadastrar_ComTituloDuplicado_DeveRetornarFalha()
    {
        // CT-CAT-007 [NEGATIVO]
        Categoria categoriaExistente = new Categoria("Alimentação");
        CadastrarCategoriaDto dto = new CadastrarCategoriaDto("ALIMENTAÇÃO");

        repositorioCategoriaMock.Setup(r => r.SelecionarTodos()).Returns([categoriaExistente]);

        Result resultado = servicoCategoria.Cadastrar(dto);

        Assert.IsTrue(resultado.IsFailed);
        repositorioCategoriaMock.Verify(r => r.Cadastrar(It.IsAny<Categoria>()), Times.Never);
    }

    [TestMethod]
    public void Editar_ParaTituloJaExistente_DeveRetornarFalha()
    {
        // CT-CAT-009 [NEGATIVO]
        Guid id1 = Guid.NewGuid();
        Guid id2 = Guid.NewGuid();

        Categoria categoriaExistente = new Categoria("Transporte");
        typeof(Categoria).GetProperty(nameof(Categoria.Id))?.SetValue(categoriaExistente, id1);

        EditarCategoriaDto dto = new EditarCategoriaDto(id2, "Transporte");

        repositorioCategoriaMock.Setup(r => r.SelecionarTodos()).Returns([categoriaExistente]);

        Result resultado = servicoCategoria.Editar(dto);

        Assert.IsTrue(resultado.IsFailed);
        repositorioCategoriaMock.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Categoria>()), Times.Never);
    }

    [TestMethod]
public void Excluir_CategoriaComDespesasVinculadas_DeveRetornarFalha()
{
    // CT-CAT-013 [NEGATIVO]
    Guid idCategoria = Guid.NewGuid();
    Categoria categoria = new Categoria("Alimentação");
    typeof(Categoria).GetProperty(nameof(Categoria.Id))?.SetValue(categoria, idCategoria);

    Despesa despesaVinculada = new Despesa();
    despesaVinculada.Categorias.Add(categoria);

    repositorioCategoriaMock.Setup(r => r.SelecionarPorId(idCategoria)).Returns(categoria);
    repositorioDespesaMock.Setup(r => r.SelecionarTodos()).Returns([despesaVinculada]);

    Result resultado = servicoCategoria.Excluir(idCategoria);

    Assert.IsTrue(resultado.IsFailed);
    repositorioCategoriaMock.Verify(r => r.Excluir(idCategoria), Times.Never);
}
    #endregion
}
