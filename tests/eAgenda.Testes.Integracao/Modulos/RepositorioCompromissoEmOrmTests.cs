using eAgenda.Dominio.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloContato;
using eAgenda.Testes.Integracao.Compartilhado.Orm;

namespace eAgenda.Testes.Integracao.Modulos.ModuloCompromisso;

[TestClass]
public sealed class RepositorioCompromissoEmOrmTests : RepositorioBaseEmOrmTests
{
    #region Testes de Inserção / Persistência

    [TestMethod]
    public void Cadastrar_CompromissoSemContato_DevePersistirNoBanco()
    {
        // CT-CMP-001 / CT-CMP-003: Cadastrar compromisso sem vincular contato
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
        repositorioCompromisso.Cadastrar(compromisso);

        // Asserção
        Compromisso? compromissoEncontrado = repositorioCompromisso.SelecionarPorId(compromisso.Id);

        Assert.IsNotNull(compromissoEncontrado);
        Assert.AreEqual(compromisso.Id, compromissoEncontrado.Id);
        Assert.AreEqual("Reunião de Alinhamento", compromissoEncontrado.Assunto);
        Assert.IsNull(compromissoEncontrado.Contato);
    }

    [TestMethod]
    public void Cadastrar_CompromissoVinculadoAContato_DevePersistirECarregarRelacionamento()
    {
        // CT-CMP-004: Cadastrar compromisso vinculado a um contato
        // Arranjo
        Contato contato = new Contato("Ana Silva", "ana@email.com", "(49) 99999-0001", "Dev", "Empresa X");
        repositorioContato.Cadastrar(contato);

        Compromisso compromisso = new Compromisso(
            assunto: "Reunião com Cliente",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(10, 0, 0),
            horaTermino: new TimeSpan(11, 0, 0),
            tipo: TipoCompromisso.Remoto,
            local: null,
            link: "https://meet.google.com/abc-defg-hij",
            contato: contato
        );

        // Ação
        repositorioCompromisso.Cadastrar(compromisso);

        // Asserção
        Compromisso? compromissoEncontrado = repositorioCompromisso.SelecionarPorId(compromisso.Id);

        Assert.IsNotNull(compromissoEncontrado);
        Assert.IsNotNull(compromissoEncontrado.Contato);
        Assert.AreEqual(contato.Id, compromissoEncontrado.Contato.Id);
        Assert.AreEqual("Ana Silva", compromissoEncontrado.Contato.Nome);
    }

    #endregion

    #region Testes de Edição

    [TestMethod]
    public void Editar_CompromissoExistente_DeveAtualizarDadosNoBanco()
    {
        // CT-CMP-019 / CT-CMP-022: Editar compromisso / Alterar tipo de Presencial para Remoto
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: "Reunião Presencial",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(15, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Sala 01",
            link: null,
            contato: null
        );
        repositorioCompromisso.Cadastrar(compromisso);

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
        bool conseguiuEditar = repositorioCompromisso.Editar(compromisso.Id, compromissoAtualizado);

        // Asserção
        Assert.IsTrue(conseguiuEditar);

        Compromisso? compromissoEncontrado = repositorioCompromisso.SelecionarPorId(compromisso.Id);
        Assert.IsNotNull(compromissoEncontrado);
        Assert.AreEqual("Reunião Remota Alterada", compromissoEncontrado.Assunto);
        Assert.AreEqual(TipoCompromisso.Remoto, compromissoEncontrado.Tipo);
        Assert.AreEqual("https://meet.google.com/xyz-123", compromissoEncontrado.Link);
    }

    #endregion

    #region Testes de Consulta e Ordenação

    [TestMethod]
    public void SelecionarTodos_DeveRetornarCompromissosOrdenadosPorDataEHora()
    {
        // CT-CMP-024: Listar todos os compromissos cadastrados
        // Arranjo
        Compromisso comp1 = new Compromisso("Compromisso Mais Tarde", DateTime.Today.AddDays(1), new TimeSpan(16, 0, 0), new TimeSpan(17, 0, 0), TipoCompromisso.Presencial, "Sala 1", null, null);
        Compromisso comp2 = new Compromisso("Compromisso Mais Cedo", DateTime.Today.AddDays(1), new TimeSpan(08, 0, 0), new TimeSpan(09, 0, 0), TipoCompromisso.Presencial, "Sala 2", null, null);
        Compromisso comp3 = new Compromisso("Compromisso Outro Dia", DateTime.Today.AddDays(2), new TimeSpan(10, 0, 0), new TimeSpan(11, 0, 0), TipoCompromisso.Presencial, "Sala 3", null, null);

        repositorioCompromisso.Cadastrar(comp1);
        repositorioCompromisso.Cadastrar(comp2);
        repositorioCompromisso.Cadastrar(comp3);

        // Ação
        List<Compromisso> lista = repositorioCompromisso.SelecionarTodos();

        // Asserção
        Assert.AreEqual(3, lista.Count);
        Assert.AreEqual("Compromisso Mais Cedo", lista[0].Assunto);
        Assert.AreEqual("Compromisso Mais Tarde", lista[1].Assunto);
        Assert.AreEqual("Compromisso Outro Dia", lista[2].Assunto);
    }

    #endregion

    #region Testes de Exclusão

    [TestMethod]
    public void Excluir_CompromissoExistente_DeveRemoverDoBanco()
    {
        // CT-CMP-025: Excluir compromisso cadastrado
        // Arranjo
        Compromisso compromisso = new Compromisso(
            assunto: "Compromisso Para Deletar",
            dataOcorrencia: DateTime.Today.AddDays(1),
            horaInicio: new TimeSpan(14, 0, 0),
            horaTermino: new TimeSpan(15, 0, 0),
            tipo: TipoCompromisso.Presencial,
            local: "Sala 01",
            link: null,
            contato: null
        );
        repositorioCompromisso.Cadastrar(compromisso);

        // Ação
        bool conseguiuExcluir = repositorioCompromisso.Excluir(compromisso.Id);

        // Asserção
        Assert.IsTrue(conseguiuExcluir);

        Compromisso? compromissoEncontrado = repositorioCompromisso.SelecionarPorId(compromisso.Id);
        Assert.IsNull(compromissoEncontrado);
    }

    #endregion
}
