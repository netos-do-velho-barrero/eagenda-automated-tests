using eAgenda.Dominio.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloContato;

namespace eAgenda.Testes.Unidade.Modulos.ModuloCompromisso;

[TestClass]
public sealed class CompromissoTests
{
    #region Testes de Validação no Cadastro (Cenários Positivos)

    [TestMethod]
    public void Validar_CompromissoPresencialComDadosValidos_DevePassarSemErros()
    {
        // CT-CMP-001: Cadastrar compromisso presencial com dados válidos
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: "Reunião de Alinhamento",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(15, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Sala de Reuniões 01",
            link: null,
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
    }

    [TestMethod]
    public void Validar_CompromissoRemotoComDadosValidos_DevePassarSemErros()
    {
        // CT-CMP-002: Cadastrar compromisso remoto com dados válidos
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: "Daily Sprint",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(09, 0, 0),
            horaTermino: new TimeSpan(09, 30, 0),
            tipo: TipoCompromisso.Remoto,
            local: null,
            link: "https://meet.google.com/abc-defg-hij",
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
    }

    [TestMethod]
    public void Validar_SemVincularContato_DevePassarSemErros()
    {
        // CT-CMP-003: Cadastrar compromisso sem vincular contato
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: "Estudo Individual",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(10, 0, 0),
            horaTermino: new TimeSpan(11, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Auditório Central",
            link: null,
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
        Assert.IsNull(compromisso.Contato);
    }

    [TestMethod]
    public void Validar_VinculadoAContato_DevePassarSemErros()
    {
        // CT-CMP-004: Cadastrar compromisso vinculado a um contato
        // Arranjo
        Contato contato = new Contato("Ana Silva", "ana@email.com", "(49) 99999-0001", "Dev", "Empresa X");

        Compromisso compromisso = new Compromisso(
            assunto: "Reunião de Alinhamento",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(15, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Sala 01",
            link: null,
            contato: contato
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
        Assert.IsNotNull(compromisso.Contato);
        Assert.AreEqual("Ana Silva", compromisso.Contato.Nome);
    }

    [TestMethod]
    public void Validar_ComAssuntoNoLimiteMinimo_DevePassarSemErros()
    {
        // Arranjo (Limite mínimo de 2 caracteres)
        Compromisso compromisso = new Compromisso(
            assunto: "Re",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(15, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Sala 01",
            link: null,
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
    }

    [TestMethod]
    public void Validar_ComAssuntoNoLimiteMaximo_DevePassarSemErros()
    {
        // CT-CMP-007: Cadastrar compromisso com assunto no limite máximo (100 caracteres)
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: new string('A', 100),
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(15, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Sala 01",
            link: null,
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
    }

    #endregion

    #region Testes de Validação no Cadastro (Cenários Negativos - Limites e Obrigatoriedade)

    [TestMethod]
    public void Validar_ComCamposObrigatoriosEmBranco_DeveRetornarErros()
    {
        // CT-CMP-005: Cadastrar compromisso com campos obrigatórios em branco
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: string.Empty,
            dataOcorrencia: default,
            horaInicio: default,
            horaTermino: default,
            tipo: (TipoCompromisso)999, // Tipo inválido
            local: null,
            link: null,
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.IsTrue(erros.Contains("O campo \"Assunto\" deve conter entre 2 e 100 caracteres."));
        Assert.IsTrue(erros.Contains("O campo \"Data de Ocorrência\" deve ser preenchido."));
        Assert.IsTrue(erros.Contains("O campo \"Hora de Início\" deve ser preenchido."));
        Assert.IsTrue(erros.Contains("O campo \"Hora de Término\" deve ser preenchido."));
        Assert.IsTrue(erros.Contains("A hora de término deve ser posterior à hora de início."));
        Assert.IsTrue(erros.Contains("O campo \"Tipo de Compromisso\" deve ser preenchido."));
    }

    [TestMethod]
    public void Validar_ComAssuntoAbaixoDoMinimo_DeveRetornarErro()
    {
        // CT-CMP-006: Cadastrar compromisso com assunto abaixo do mínimo (1 caractere)
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: "A",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(15, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Sala 01",
            link: null,
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Assunto\" deve conter entre 2 e 100 caracteres.", erros.First());
    }

    [TestMethod]
    public void Validar_ComAssuntoAcimaDoMaximo_DeveRetornarErro()
    {
        // CT-CMP-008: Cadastrar compromisso com assunto acima do máximo (101 caracteres)
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: new string('A', 101),
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(15, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Sala 01",
            link: null,
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Assunto\" deve conter entre 2 e 100 caracteres.", erros.First());
    }

    [TestMethod]
    public void Validar_PresencialSemInformarLocal_DeveRetornarErro()
    {
        // CT-CMP-009: Cadastrar compromisso presencial sem informar o local
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: "Reunião Presencial",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(15, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: string.Empty,
            link: null,
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Local\" deve ser preenchido para compromissos presenciais.", erros.First());
    }

    [TestMethod]
    public void Validar_RemotoSemInformarLink_DeveRetornarErro()
    {
        // CT-CMP-010: Cadastrar compromisso remoto sem informar o link
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: "Reunião Remota",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(15, 0, 0),
            tipo: TipoCompromisso.Remoto,
            local: null,
            link: string.Empty,
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Link\" deve ser preenchido para compromissos remotos.", erros.First());
    }

    #endregion

    #region Testes de Regras de Horários

    [TestMethod]
    public void Validar_ComHoraTerminoAnteriorAInício_DeveRetornarErro()
    {
        // CT-CMP-012: Cadastrar compromisso com hora de término anterior à de início
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: "Reunião",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(15, 0, 0),
            horaTermino: new TimeSpan(14, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Sala 01",
            link: null,
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("A hora de término deve ser posterior à hora de início.", erros.First());
    }

    [TestMethod]
    public void Validar_ComHoraTerminoIgualAInício_DeveRetornarErro()
    {
        // CT-CMP-013: Cadastrar compromisso com hora de término igual à de início
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: "Reunião",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(14, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Sala 01",
            link: null,
            contato: null
        );

        // Ação
        List<string> erros = compromisso.Validar();

        // Asserção
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("A hora de término deve ser posterior à hora de início.", erros.First());
    }

    #endregion

    #region Testes de Atualização/Edição

    [TestMethod]
    public void Atualizar_ComDadosValidos_DeveAtualizarAsPropriedadesEPassarNaValidacao()
    {
        // CT-CMP-019 / CT-CMP-022: Editar compromisso / Alterar tipo de Presencial para Remoto
        // Arranjo
        Compromisso compromissoOriginal = new Compromisso(
            assunto: "Reunião Presencial",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(15, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Sala 01",
            link: null,
            contato: null
        );

        Compromisso compromissoAtualizado = new Compromisso(
            assunto: "Reunião Remota Alterada",
            dataOcorrencia: DateTime.Today.AddDays(2),
            horaInicio: new TimeSpan(16, 0, 0),
            horaTermino: new TimeSpan(17, 0, 0),
            tipo: TipoCompromisso.Remoto,
            local: null,
            link: "https://meet.google.com/xyz-123",
            contato: null
        );

        // Ação
        compromissoOriginal.Atualizar(compromissoAtualizado);
        List<string> erros = compromissoOriginal.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
        Assert.AreEqual("Reunião Remota Alterada", compromissoOriginal.Assunto);
        Assert.AreEqual(DateTime.Today.AddDays(2), compromissoOriginal.DataOcorrencia);
        Assert.AreEqual(new TimeSpan(16, 0, 0), compromissoOriginal.HoraInicio);
        Assert.AreEqual(new TimeSpan(17, 0, 0), compromissoOriginal.HoraTermino);
        Assert.AreEqual(TipoCompromisso.Remoto, compromissoOriginal.Tipo);
        Assert.IsNull(compromissoOriginal.Local);
        Assert.AreEqual("https://meet.google.com/xyz-123", compromissoOriginal.Link);
    }

    #endregion
}
