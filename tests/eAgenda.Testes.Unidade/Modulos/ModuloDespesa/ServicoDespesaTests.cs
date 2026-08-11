using eAgenda.Aplicacao.Modulos.ModuloDespesa;
using eAgenda.Dominio.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloDespesa;
using FluentResults;
using Moq;

namespace eAgenda.Testes.Unidade.Modulos.ModuloDespesa;

[TestClass]
public sealed class ServicoDespesaTests
{
    private Mock<IRepositorioDespesa> repositorioDespesaMock = null!;
    private Mock<IRepositorioCategoria> repositorioCategoriaMock = null!;
    private ServicoDespesa servicoDespesa = null!;

    [TestInitialize]
    public void Setup()
    {
        repositorioDespesaMock = new Mock<IRepositorioDespesa>();
        repositorioCategoriaMock = new Mock<IRepositorioCategoria>();

        // Evita ArgumentNullException retornando listas vazias por padrão
        repositorioCategoriaMock.Setup(r => r.SelecionarTodos()).Returns([]);
        repositorioDespesaMock.Setup(r => r.SelecionarTodos()).Returns([]);

        servicoDespesa = new ServicoDespesa(
            repositorioDespesaMock.Object,
            repositorioCategoriaMock.Object
        );
    }

    #region --- CENÁRIOS POSITIVOS ---

    [TestMethod]
    public void Cadastrar_ComDadosValidos_DevePersistirComSucesso()
    {
        // CT-DES-001 [POSITIVO]
        Guid idCategoria = Guid.NewGuid();
        Categoria categoria = new Categoria("Alimentação");
        typeof(Categoria).GetProperty(nameof(Categoria.Id))?.SetValue(categoria, idCategoria);

        CadastrarDespesaDto dto = new CadastrarDespesaDto(
            "Almoço de negócios",
            DateTime.Now,
            50.00m,
            FormaPagamento.AVista,
            [idCategoria]
        );

        repositorioCategoriaMock.Setup(r => r.SelecionarPorId(idCategoria)).Returns(categoria);
        repositorioCategoriaMock.Setup(r => r.SelecionarTodos()).Returns([categoria]);

        Result resultado = servicoDespesa.Cadastrar(dto);

        Assert.IsTrue(resultado.IsSuccess);
        repositorioDespesaMock.Verify(r => r.Cadastrar(It.IsAny<Despesa>()), Times.Once);
    }

    [TestMethod]
    public void Editar_ComDadosValidos_DeveEditarComSucesso()
    {
        // CT-DES-008 [POSITIVO]
        Guid idDespesa = Guid.NewGuid();
        Guid idCategoria = Guid.NewGuid();

        Categoria categoria = new Categoria("Alimentação");
        typeof(Categoria).GetProperty(nameof(Categoria.Id))?.SetValue(categoria, idCategoria);

        Despesa despesaExistente = new Despesa("Almoço", DateTime.Now, 50.00m, FormaPagamento.AVista, [categoria]);
        typeof(Despesa).GetProperty(nameof(Despesa.Id))?.SetValue(despesaExistente, idDespesa);

        EditarDespesaDto dto = new EditarDespesaDto(
            idDespesa,
            "Almoço e Reunião",
            DateTime.Now,
            75.00m,
            FormaPagamento.Credito,
            [idCategoria]
        );

        repositorioDespesaMock.Setup(r => r.SelecionarPorId(idDespesa)).Returns(despesaExistente);
        repositorioCategoriaMock.Setup(r => r.SelecionarPorId(idCategoria)).Returns(categoria);
        repositorioCategoriaMock.Setup(r => r.SelecionarTodos()).Returns([categoria]);
        repositorioDespesaMock.Setup(r => r.Editar(idDespesa, It.IsAny<Despesa>())).Returns(true);

        Result resultado = servicoDespesa.Editar(dto);

        Assert.IsTrue(resultado.IsSuccess);
        repositorioDespesaMock.Verify(r => r.Editar(idDespesa, It.IsAny<Despesa>()), Times.Once);
    }

    [TestMethod]
    public void SelecionarPorId_DeveRetornarDetalhesDaDespesa()
    {
        // CT-DES-010 [POSITIVO]
        Guid id = Guid.NewGuid();
        List<Categoria> categorias = [new Categoria("Alimentação")];
        Despesa despesa = new Despesa("Almoço", DateTime.Now, 50.00m, FormaPagamento.AVista, categorias);

        repositorioDespesaMock.Setup(r => r.SelecionarPorId(id)).Returns(despesa);

        Result<DetalhesDespesaDto> resultado = servicoDespesa.SelecionarPorId(id);

        Assert.IsTrue(resultado.IsSuccess);
        Assert.AreEqual("Almoço", resultado.Value.Descricao);
        Assert.AreEqual(50.00m, resultado.Value.Valor);
        repositorioDespesaMock.Verify(r => r.SelecionarPorId(id), Times.Once);
    }

    [TestMethod]
    public void SelecionarTodos_DeveRetornarListaDeDespesas()
    {
        // CT-DES-011 [POSITIVO]
        List<Categoria> categorias = [new Categoria("Geral")];
        List<Despesa> despesas =
        [
            new Despesa("Almoço", DateTime.Now, 50.00m, FormaPagamento.AVista, categorias),
            new Despesa("Uber", DateTime.Now, 25.00m, FormaPagamento.Debito, categorias)
        ];

        repositorioDespesaMock.Setup(r => r.SelecionarTodos()).Returns(despesas);

        List<ListarDespesasDto> resultado = servicoDespesa.SelecionarTodos();

        Assert.AreEqual(2, resultado.Count);
        repositorioDespesaMock.Verify(r => r.SelecionarTodos(), Times.Once);
    }

    [TestMethod]
    public void Excluir_DespesaExistente_DeveExcluirComSucesso()
    {
        // CT-DES-012 [POSITIVO]
        Guid id = Guid.NewGuid();
        List<Categoria> categorias = [new Categoria("Alimentação")];
        Despesa despesa = new Despesa("Almoço", DateTime.Now, 50.00m, FormaPagamento.AVista, categorias);

        repositorioDespesaMock.Setup(r => r.SelecionarPorId(id)).Returns(despesa);
        repositorioDespesaMock.Setup(r => r.Excluir(id)).Returns(true);

        Result resultado = servicoDespesa.Excluir(id);

        Assert.IsTrue(resultado.IsSuccess);
        repositorioDespesaMock.Verify(r => r.Excluir(id), Times.Once);
    }

    #endregion

    #region --- CENÁRIOS NEGATIVOS ---

    [TestMethod]
    public void Cadastrar_ComDadosInvalidos_DeveRetornarFalha()
    {
        // CT-DES-005 [NEGATIVO]
        Guid idCategoria = Guid.NewGuid();
        Categoria categoria = new Categoria("Alimentação");
        typeof(Categoria).GetProperty(nameof(Categoria.Id))?.SetValue(categoria, idCategoria);

        repositorioCategoriaMock.Setup(r => r.SelecionarTodos()).Returns([categoria]);

        CadastrarDespesaDto dto = new CadastrarDespesaDto(
            "A", // Descrição inválida (< 2 caracteres)
            DateTime.Now,
            50.00m,
            FormaPagamento.AVista,
            [idCategoria]
        );

        Result resultado = servicoDespesa.Cadastrar(dto);

        Assert.IsTrue(resultado.IsFailed);
        repositorioDespesaMock.Verify(r => r.Cadastrar(It.IsAny<Despesa>()), Times.Never);
    }

    [TestMethod]
    public void Editar_DespesaNaoEncontrada_DeveRetornarFalha()
    {
        // CT-DES-009 [NEGATIVO]
        Guid idInexistente = Guid.NewGuid();
        Guid idCategoria = Guid.NewGuid();

        EditarDespesaDto dto = new EditarDespesaDto(
            idInexistente,
            "Almoço",
            DateTime.Now,
            50.00m,
            FormaPagamento.AVista,
            [idCategoria]
        );

        repositorioCategoriaMock.Setup(r => r.SelecionarTodos()).Returns([]);
        repositorioDespesaMock.Setup(r => r.SelecionarPorId(idInexistente)).Returns((Despesa?)null);

        Result resultado = servicoDespesa.Editar(dto);

        Assert.IsTrue(resultado.IsFailed);
        repositorioDespesaMock.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Despesa>()), Times.Never);
    }

    [TestMethod]
    public void Excluir_DespesaNaoEncontrada_DeveRetornarFalha()
    {
        // CT-DES-013 [NEGATIVO]
        Guid idInexistente = Guid.NewGuid();

        repositorioDespesaMock.Setup(r => r.SelecionarPorId(idInexistente)).Returns((Despesa?)null);

        Result resultado = servicoDespesa.Excluir(idInexistente);

        Assert.IsTrue(resultado.IsFailed);
        repositorioDespesaMock.Verify(r => r.Excluir(idInexistente), Times.Never);
    }

    #endregion
}
