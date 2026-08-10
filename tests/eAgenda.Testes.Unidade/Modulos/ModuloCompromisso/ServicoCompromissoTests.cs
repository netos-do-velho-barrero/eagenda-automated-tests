using eAgenda.Aplicacao.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloContato;
using FluentResults;
using Moq;

namespace eAgenda.Testes.Aplicacao.Modulos.ModuloCompromisso;

[TestClass]
public sealed class ServicoCompromissoTests
{
    private Mock<IRepositorioCompromisso> _repositorioCompromissoMock = null!;
    private Mock<IRepositorioContato> _repositorioContatoMock = null!;
    private ServicoCompromisso _servico = null!;

    [TestInitialize]
    public void Inicializar()
    {
        _repositorioCompromissoMock = new Mock<IRepositorioCompromisso>();
        _repositorioContatoMock = new Mock<IRepositorioContato>();

        _servico = new ServicoCompromisso(
            _repositorioCompromissoMock.Object,
            _repositorioContatoMock.Object
        );
    }

    #region Testes de Cadastro / Inserção (Cenários Positivos e Validações)

    [TestMethod]
    public void Cadastrar_ComDadosValidos_DeveRetornarSucesso()
    {
        // CT-CMP-001 / CT-CMP-003: Cadastrar compromisso com dados válidos
        // Arranjo
        CadastrarCompromissoDto dto = new CadastrarCompromissoDto(
            Assunto: "Reunião de Alinhamento",
            DataOcorrencia: DateTime.Today.AddDays(1),
            HoraInicio: new TimeSpan(14, 0, 0),
            HoraTermino: new TimeSpan(15, 0, 0),
            Tipo: TipoCompromisso.Presencial,
            Local: "Sala 01",
            Link: null,
            ContatoId: null
        );

        _repositorioCompromissoMock.Setup(r => r.SelecionarTodos()).Returns(new List<Compromisso>());

        // Ação
        Result resultado = _servico.Cadastrar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsSuccess);
        _repositorioCompromissoMock.Verify(r => r.Cadastrar(It.IsAny<Compromisso>()), Times.Once);
    }

    [TestMethod]
    public void Cadastrar_ComContatoInexistente_DeveRetornarFalha()
    {
        // Arranjo
        Guid contatoInexistenteId = Guid.NewGuid();

        CadastrarCompromissoDto dto = new CadastrarCompromissoDto(
            Assunto: "Reunião de Alinhamento",
            DataOcorrencia: DateTime.Today.AddDays(1),
            HoraInicio: new TimeSpan(14, 0, 0),
            HoraTermino: new TimeSpan(15, 0, 0),
            Tipo: TipoCompromisso.Presencial,
            Local: "Sala 01",
            Link: null,
            ContatoId: contatoInexistenteId
        );

        _repositorioContatoMock.Setup(r => r.SelecionarPorId(contatoInexistenteId)).Returns((Contato?)null);

        // Ação
        Result resultado = _servico.Cadastrar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Selecione um contato válido.", resultado.Errors.First().Message);
        _repositorioCompromissoMock.Verify(r => r.Cadastrar(It.IsAny<Compromisso>()), Times.Never);
    }

    #endregion

    #region Testes de Regras de Sobreposição / Conflito de Horário

    [TestMethod]
    public void Cadastrar_ComSobreposicaoParcialDeHorario_DeveRetornarFalha()
    {
        // CT-CMP-014: Cadastrar compromisso com sobreposição parcial de horário
        // Arranjo
        DateTime data = DateTime.Today.AddDays(1);

        Compromisso existente = new Compromisso(
            "Reunião Existente", data, new TimeSpan(14, 0, 0), new TimeSpan(16, 0, 0),
            TipoCompromisso.Presencial, "Sala 01", null, null
        );

        _repositorioCompromissoMock.Setup(r => r.SelecionarTodos()).Returns(new List<Compromisso> { existente });

        // Novo compromisso tentando entrar das 15:00 às 17:00 (conflito das 15:00 às 16:00)
        CadastrarCompromissoDto dto = new CadastrarCompromissoDto(
            Assunto: "Novo Compromisso", DataOcorrencia: data,
            HoraInicio: new TimeSpan(15, 0, 0), HoraTermino: new TimeSpan(17, 0, 0),
            Tipo: TipoCompromisso.Presencial, Local: "Sala 02", Link: null, ContatoId: null
        );

        // Ação
        Result resultado = _servico.Cadastrar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Já existe um compromisso cadastrado neste intervalo de horário.", resultado.Errors.First().Message);
    }

    [TestMethod]
    public void Cadastrar_TotalmenteContidoEmOutroExistente_DeveRetornarFalha()
    {
        // CT-CMP-015: Cadastrar compromisso totalmente contido em outro existente
        // Arranjo
        DateTime data = DateTime.Today.AddDays(1);

        Compromisso existente = new Compromisso(
            "Reunião Longa", data, new TimeSpan(13, 0, 0), new TimeSpan(18, 0, 0),
            TipoCompromisso.Presencial, "Sala 01", null, null
        );

        _repositorioCompromissoMock.Setup(r => r.SelecionarTodos()).Returns(new List<Compromisso> { existente });

        // Novo compromisso das 14:00 às 15:00 (dentro do horário do outro)
        CadastrarCompromissoDto dto = new CadastrarCompromissoDto(
            Assunto: "Reunião Curta", DataOcorrencia: data,
            HoraInicio: new TimeSpan(14, 0, 0), HoraTermino: new TimeSpan(15, 0, 0),
            Tipo: TipoCompromisso.Presencial, Local: "Sala 02", Link: null, ContatoId: null
        );

        // Ação
        Result resultado = _servico.Cadastrar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Já existe um compromisso cadastrado neste intervalo de horário.", resultado.Errors.First().Message);
    }

    [TestMethod]
    public void Cadastrar_QueEnglobaOutroExistente_DeveRetornarFalha()
    {
        // CT-CMP-016: Cadastrar compromisso que engloba outro existente
        // Arranjo
        DateTime data = DateTime.Today.AddDays(1);

        Compromisso existente = new Compromisso(
            "Reunião Curta", data, new TimeSpan(14, 0, 0), new TimeSpan(15, 0, 0),
            TipoCompromisso.Presencial, "Sala 01", null, null
        );

        _repositorioCompromissoMock.Setup(r => r.SelecionarTodos()).Returns(new List<Compromisso> { existente });

        // Novo compromisso das 13:00 às 16:00 (engloba o existente)
        CadastrarCompromissoDto dto = new CadastrarCompromissoDto(
            Assunto: "Reunião Gigante", DataOcorrencia: data,
            HoraInicio: new TimeSpan(13, 0, 0), HoraTermino: new TimeSpan(16, 0, 0),
            Tipo: TipoCompromisso.Presencial, Local: "Sala 02", Link: null, ContatoId: null
        );

        // Ação
        Result resultado = _servico.Cadastrar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Já existe um compromisso cadastrado neste intervalo de horário.", resultado.Errors.First().Message);
    }

    [TestMethod]
    public void Cadastrar_ImediatamenteAposOutro_DevePermitirSemErros()
    {
        // CT-CMP-017: Cadastrar compromisso imediatamente após outro (limite sem sobreposição)
        // Arranjo
        DateTime data = DateTime.Today.AddDays(1);

        Compromisso existente = new Compromisso(
            "Reunião Manhã", data, new TimeSpan(14, 0, 0), new TimeSpan(15, 0, 0),
            TipoCompromisso.Presencial, "Sala 01", null, null
        );

        _repositorioCompromissoMock.Setup(r => r.SelecionarTodos()).Returns(new List<Compromisso> { existente });

        // Começa às 15:00 exatas (mesmo minuto em que o outro termina)
        CadastrarCompromissoDto dto = new CadastrarCompromissoDto(
            Assunto: "Reunião Tarde", DataOcorrencia: data,
            HoraInicio: new TimeSpan(15, 0, 0), HoraTermino: new TimeSpan(16, 0, 0),
            Tipo: TipoCompromisso.Presencial, Local: "Sala 02", Link: null, ContatoId: null
        );

        // Ação
        Result resultado = _servico.Cadastrar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsSuccess);
    }

    [TestMethod]
    public void Cadastrar_MesmoHorarioEmDataDiferente_DevePermitirSemErros()
    {
        // CT-CMP-018: Cadastrar compromisso no mesmo horário em data diferente
        // Arranjo
        Compromisso existenteHoje = new Compromisso(
            "Reunião Hoje", DateTime.Today, new TimeSpan(14, 0, 0), new TimeSpan(15, 0, 0),
            TipoCompromisso.Presencial, "Sala 01", null, null
        );

        _repositorioCompromissoMock.Setup(r => r.SelecionarTodos()).Returns(new List<Compromisso> { existenteHoje });

        // Mesmo horário, porém no dia seguinte
        CadastrarCompromissoDto dto = new CadastrarCompromissoDto(
            Assunto: "Reunião Amanhã", DataOcorrencia: DateTime.Today.AddDays(1),
            HoraInicio: new TimeSpan(14, 0, 0), HoraTermino: new TimeSpan(15, 0, 0),
            Tipo: TipoCompromisso.Presencial, Local: "Sala 01", Link: null, ContatoId: null
        );

        // Ação
        Result resultado = _servico.Cadastrar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsSuccess);
    }

    #endregion

    #region Testes de Edição e Conflitos

    [TestMethod]
    public void Editar_GerandoConflitoComOutroExistente_DeveRetornarFalha()
    {
        // CT-CMP-020: Editar compromisso gerando conflito com outro existente
        // Arranjo
        DateTime data = DateTime.Today.AddDays(1);
        Guid idCompromissoSendoEditado = Guid.NewGuid();
        Guid idOutroCompromisso = Guid.NewGuid();

        Compromisso outroCompromisso = new Compromisso(
            "Outra Reunião", data, new TimeSpan(14, 0, 0), new TimeSpan(15, 0, 0),
            TipoCompromisso.Presencial, "Sala 01", null, null
        )
        { Id = idOutroCompromisso };

        Compromisso compromissoEditado = new Compromisso(
            "Meu Compromisso", data, new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0),
            TipoCompromisso.Presencial, "Sala 02", null, null
        )
        { Id = idCompromissoSendoEditado };

        _repositorioCompromissoMock.Setup(r => r.SelecionarTodos()).Returns(new List<Compromisso> { outroCompromisso, compromissoEditado });

        // Tentando mudar meu compromisso para o mesmo horário do outro (14:00 às 15:00)
        EditarCompromissoDto dto = new EditarCompromissoDto(
            Id: idCompromissoSendoEditado, Assunto: "Meu Compromisso Alterado", DataOcorrencia: data,
            HoraInicio: new TimeSpan(14, 0, 0), HoraTermino: new TimeSpan(15, 0, 0),
            Tipo: TipoCompromisso.Presencial, Local: "Sala 02", Link: null, ContatoId: null
        );

        // Ação
        Result resultado = _servico.Editar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsFailed);
        Assert.AreEqual("Já existe um compromisso cadastrado neste intervalo de horário.", resultado.Errors.First().Message);
    }

    [TestMethod]
    public void Editar_MantendoOProprioHorario_DevePermitirSemErros()
    {
        // CT-CMP-021: Editar compromisso mantendo o próprio horário
        // Arranjo
        DateTime data = DateTime.Today.AddDays(1);
        Guid idCompromisso = Guid.NewGuid();

        Compromisso compromissoOriginal = new Compromisso(
            "Reunião de Time", data, new TimeSpan(14, 0, 0), new TimeSpan(15, 0, 0),
            TipoCompromisso.Presencial, "Sala 01", null, null
        )
        { Id = idCompromisso };

        _repositorioCompromissoMock.Setup(r => r.SelecionarTodos()).Returns(new List<Compromisso> { compromissoOriginal });
        _repositorioCompromissoMock.Setup(r => r.Editar(idCompromisso, It.IsAny<Compromisso>())).Returns(true);

        // Editando apenas o assunto e mantendo o horário
        EditarCompromissoDto dto = new EditarCompromissoDto(
            Id: idCompromisso, Assunto: "Reunião de Time - Urgente", DataOcorrencia: data,
            HoraInicio: new TimeSpan(14, 0, 0), HoraTermino: new TimeSpan(15, 0, 0),
            Tipo: TipoCompromisso.Presencial, Local: "Sala 01", Link: null, ContatoId: null
        );

        // Ação
        Result resultado = _servico.Editar(dto);

        // Asserção
        Assert.IsTrue(resultado.IsSuccess);
    }

    #endregion
}
