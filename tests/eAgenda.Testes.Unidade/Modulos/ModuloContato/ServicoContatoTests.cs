using System.Timers;
using eAgenda.Aplicacao.Modulos.ModuloContato;
using eAgenda.Dominio.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloContato;
using FluentResults;
using Moq;

namespace eAgenda.Testes.Unidade.Modulos.ModuloContato;

[TestClass]
public sealed class ServicoContatoTests
{
    private Mock<IRepositorioContato> repositorioContatoMock = null!;
    private Mock<IRepositorioCompromisso> repositorioCompromissoMock = null!;
    private ServicoContato servicoContato = null!;

    [TestInitialize]
    public void Setup()
    {
        repositorioContatoMock = new Mock<IRepositorioContato>();
        repositorioCompromissoMock = new Mock<IRepositorioCompromisso>();

        servicoContato = new ServicoContato(
            repositorioContatoMock.Object,
            repositorioCompromissoMock.Object
        );
    }

    #region --- CENÁRIOS POSITIVOS ---

    [TestMethod]
    public void Cadastrar_ComTodosOsCamposPreenchidos_DevePersistirComSucesso()
    {
        // CT-CON-001 [POSITIVO]
        // Arrange
        CadastrarContatoDto dto = new CadastrarContatoDto(
            "Ana Silva",
            "ana@email.com",
            "(49) 99999-0001",
            "Desenvolvedora",
            "Empresa X"
        );

        repositorioContatoMock.Setup(r => r.SelecionarTodos()).Returns([]);

        // Act
        Result resultado = servicoContato.Cadastrar(dto);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioContatoMock.Verify(r => r.Cadastrar(It.IsAny<Contato>()), Times.Once);
    }

    [TestMethod]
    public void Cadastrar_ApenasComCamposObrigatorios_DevePersistirComSucesso()
    {
        // CT-CON-002 [POSITIVO]
        // Arrange
        CadastrarContatoDto dto = new CadastrarContatoDto(
            "Ana Silva",
            "ana@email.com",
            "(49) 99999-0001",
            null,
            null
        );

        repositorioContatoMock.Setup(r => r.SelecionarTodos()).Returns([]);

        // Act
        Result resultado = servicoContato.Cadastrar(dto);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioContatoMock.Verify(r => r.Cadastrar(It.IsAny<Contato>()), Times.Once);
    }

    [TestMethod]
    public void Editar_ComDadosValidos_DeveEditarComSucesso()
    {
        // CT-CON-015 [POSITIVO]
        // Arrange
        Guid id = Guid.NewGuid();
        EditarContatoDto dto = new EditarContatoDto(
            id,
            "Ana Clara",
            "ana.clara@email.com",
            "(49) 98888-0000",
            "Gerente",
            "Empresa Y"
        );

        repositorioContatoMock.Setup(r => r.SelecionarTodos()).Returns([]);
        repositorioContatoMock.Setup(r => r.Editar(id, It.IsAny<Contato>())).Returns(true);

        // Act
        Result resultado = servicoContato.Editar(dto);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioContatoMock.Verify(r => r.Editar(id, It.IsAny<Contato>()), Times.Once);
    }

    [TestMethod]
    public void Editar_MantendoProprioEmailETelefone_DeveEditarComSucesso()
    {
        // CT-CON-017 [POSITIVO]
        // Arrange
        Guid id = Guid.NewGuid();
        Contato contatoExistente = new Contato("Ana Silva", "ana@email.com", "(49) 99999-0001", "Dev", "Empresa X");
        typeof(Contato).GetProperty(nameof(Contato.Id))?.SetValue(contatoExistente, id);

        EditarContatoDto dto = new EditarContatoDto(
            id,
            "Ana Silva Alterada",
            "ana@email.com",
            "(49) 99999-0001",
            "Dev Senior",
            "Empresa X"
        );

        repositorioContatoMock.Setup(r => r.SelecionarTodos()).Returns([contatoExistente]);
        repositorioContatoMock.Setup(r => r.Editar(id, It.IsAny<Contato>())).Returns(true);

        // Act
        Result resultado = servicoContato.Editar(dto);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioContatoMock.Verify(r => r.Editar(id, It.IsAny<Contato>()), Times.Once);
    }

    [TestMethod]
    public void SelecionarPorId_VisualizarDadosDeUmContato_DeveRetornarDetalhes()
    {
        // CT-CON-018 [POSITIVO]
        // Arrange
        Guid id = Guid.NewGuid();
        Contato contato = new Contato("Ana Silva", "ana@email.com", "(49) 99999-0001", "Dev", "Empresa X");

        repositorioContatoMock.Setup(r => r.SelecionarPorId(id)).Returns(contato);

        // Act
        Result<DetalhesContatoDto> resultado = servicoContato.SelecionarPorId(id);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        Assert.AreEqual("Ana Silva", resultado.Value.Nome);
        Assert.AreEqual("ana@email.com", resultado.Value.Email);
        repositorioContatoMock.Verify(r => r.SelecionarPorId(id), Times.Once);
    }

    [TestMethod]
    public void SelecionarTodos_ListarTodosOsContatos_DeveRetornarLista()
    {
        // CT-CON-019 [POSITIVO]
        // Arrange
        List<Contato> contatos = new List<Contato>
        {
            new Contato("Ana", "ana@email.com", "49999990001", null, null),
            new Contato("Bruno", "bruno@email.com", "49999990002", null, null)
        };

        repositorioContatoMock.Setup(r => r.SelecionarTodos()).Returns(contatos);

        // Act
        List<ListarContatosDto> resultado = servicoContato.SelecionarTodos();

        // Assert
        Assert.AreEqual(2, resultado.Count);
        repositorioContatoMock.Verify(r => r.SelecionarTodos(), Times.Once);
    }

    [TestMethod]
    public void Excluir_ContatoSemCompromissosVinculados_DeveExcluirComSucesso()
    {
        // CT-CON-020 [POSITIVO]
        // Arrange
        Guid id = Guid.NewGuid();
        Contato contato = new Contato("Ana Silva", "ana@email.com", "(49) 99999-0001", null, null);

        repositorioContatoMock.Setup(r => r.SelecionarPorId(id)).Returns(contato);
        repositorioCompromissoMock.Setup(r => r.SelecionarTodos()).Returns([]);

        // Act
        Result resultado = servicoContato.Excluir(id);

        // Assert
        Assert.IsTrue(resultado.IsSuccess);
        repositorioContatoMock.Verify(r => r.Excluir(id), Times.Once);
    }

    #endregion

    #region --- CENÁRIOS NEGATIVOS ---

    [TestMethod]
    public void Cadastrar_ComCamposObrigatoriosEmBranco_DeveRetornarFalha()
    {
        // CT-CON-003 [NEGATIVO]
        // Arrange
        CadastrarContatoDto dto = new CadastrarContatoDto(
            "", // Nome em branco
            "", // Email em branco
            "", // Telefone em branco
            null,
            null
        );

        repositorioContatoMock.Setup(r => r.SelecionarTodos()).Returns([]);

        // Act
        Result resultado = servicoContato.Cadastrar(dto);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        repositorioContatoMock.Verify(r => r.Cadastrar(It.IsAny<Contato>()), Times.Never);
    }

    [TestMethod]
    public void Cadastrar_ComEmailDuplicado_DeveRetornarFalha()
    {
        // CT-CON-010 [NEGATIVO]
        // Arrange
        Contato contatoExistente = new Contato("Carlos", "ana@email.com", "(49) 98888-8888", null, null);
        CadastrarContatoDto dto = new CadastrarContatoDto("Ana Silva", " ANA@EMAIL.COM ", "(49) 99999-0001", null, null);

        repositorioContatoMock.Setup(r => r.SelecionarTodos()).Returns([contatoExistente]);

        // Act
        Result resultado = servicoContato.Cadastrar(dto);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Email", resultado.Errors.Single().Metadata["Campo"]);
        Assert.Contains("Já existe um contato com este email", resultado.Errors.Single().Message);
        repositorioContatoMock.Verify(r => r.Cadastrar(It.IsAny<Contato>()), Times.Never);
    }

    [TestMethod]
    public void Cadastrar_ComTelefoneDuplicado_DeveRetornarFalha()
    {
        // CT-CON-014 [NEGATIVO]
        // Arrange
        Contato contatoExistente = new Contato("Carlos", "carlos@email.com", "49999990001", null, null);
        CadastrarContatoDto dto = new CadastrarContatoDto("Ana Silva", "ana@email.com", "(49) 99999-0001", null, null);

        repositorioContatoMock.Setup(r => r.SelecionarTodos()).Returns([contatoExistente]);

        // Act
        Result resultado = servicoContato.Cadastrar(dto);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Telefone", resultado.Errors.Single().Metadata["Campo"]);
        Assert.Contains("Já existe um contato com este telefone", resultado.Errors.Single().Message);
        repositorioContatoMock.Verify(r => r.Cadastrar(It.IsAny<Contato>()), Times.Never);
    }

    [TestMethod]
    public void Editar_ParaEmailJaUtilizadoPorOutroContato_DeveRetornarFalha()
    {
        // CT-CON-016 [NEGATIVO]
        // Arrange
        Guid idContato1 = Guid.NewGuid();
        Guid idContato2 = Guid.NewGuid();

        Contato contato1 = new Contato("Carlos", "existente@email.com", "(49) 91111-1111", null, null);
        typeof(Contato).GetProperty(nameof(Contato.Id))?.SetValue(contato1, idContato1);

        EditarContatoDto dto = new EditarContatoDto(
            idContato2,
            "Ana Silva",
            "existente@email.com",
            "(49) 99999-0001",
            null,
            null
        );

        repositorioContatoMock.Setup(r => r.SelecionarTodos()).Returns([contato1]);

        // Act
        Result resultado = servicoContato.Editar(dto);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Email", resultado.Errors.Single().Metadata["Campo"]);
        Assert.Contains("Já existe um contato com este email", resultado.Errors.Single().Message);
        repositorioContatoMock.Verify(r => r.Editar(It.IsAny<Guid>(), It.IsAny<Contato>()), Times.Never);
    }

    [TestMethod]
    public void Excluir_ContatoComCompromissosVinculados_DeveRetornarFalha()
    {
        // CT-CON-021 [NEGATIVO]
        // Arrange
        Guid idContato = Guid.NewGuid();
        Contato contato = new Contato("Ana Silva", "ana@email.com", "(49) 99999-0001", null, null);
        typeof(Contato).GetProperty(nameof(Contato.Id))?.SetValue(contato, idContato);

        Compromisso compromissoVinculado = new Compromisso();
        typeof(Compromisso).GetProperty(nameof(Compromisso.Contato))?.SetValue(compromissoVinculado, contato);

        repositorioContatoMock.Setup(r => r.SelecionarPorId(idContato)).Returns(contato);
        repositorioCompromissoMock.Setup(r => r.SelecionarTodos()).Returns([compromissoVinculado]);

        // Act
        Result resultado = servicoContato.Excluir(idContato);

        // Assert
        Assert.IsTrue(resultado.IsFailed);
        Assert.Contains("possui compromissos vinculados", resultado.Errors.Single().Message);
        repositorioContatoMock.Verify(r => r.Excluir(idContato), Times.Never);
    }

    #endregion
}
