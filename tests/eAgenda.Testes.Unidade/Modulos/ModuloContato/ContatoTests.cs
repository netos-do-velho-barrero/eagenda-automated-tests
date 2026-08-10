using eAgenda.Dominio.Modulos.ModuloContato;

namespace eAgenda.Testes.Unidade.Modulos.ModuloContato;

[TestClass]
public sealed class ContatoTests
{
    #region Testes de Validação no Cadastro (Cenários Positivos)

    [TestMethod]
    public void Validar_ComTodosOsCamposPreenchidos_DevePassarSemErros()
    {
        // CT-CON-001: Cadastrar contato com todos os campos preenchidos
        // Arranjo
        Contato contato = new Contato(
            nome: "Ana Silva",
            email: "ana@email.com",
            telefone: "(49) 99999-0001",
            cargo: "Desenvolvedora",
            empresa: "Empresa X"
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
    }

    [TestMethod]
    public void Validar_ApenasComCamposObrigatorios_DevePassarSemErros()
    {
        // CT-CON-002: Cadastrar contato apenas com os campos obrigatórios (cargo e empresa nulos/vazios)
        // Arranjo
        Contato contato = new Contato(
            nome: "Ana Silva",
            email: "ana@email.com",
            telefone: "(49) 99999-0001",
            cargo: null,
            empresa: null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
    }

    [TestMethod]
    public void Validar_ComNomeNoLimiteMinimo_DevePassarSemErros()
    {
        // CT-CON-005: Cadastrar contato com nome no limite mínimo (2 caracteres)
        // Arranjo
        Contato contato = new Contato(
            nome: "An",
            email: "ana@email.com",
            telefone: "(49) 99999-0001",
            cargo: null,
            empresa: null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
    }

    [TestMethod]
    public void Validar_ComNomeNoLimiteMaximo_DevePassarSemErros()
    {
        // CT-CON-006: Cadastrar contato com nome no limite máximo (100 caracteres)
        // Arranjo
        Contato contato = new Contato(
            nome: new string('A', 100),
            email: "ana@email.com",
            telefone: "(49) 99999-0001",
            cargo: null,
            empresa: null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
    }

    [TestMethod]
    public void Validar_ComTelefoneFixoValido_DevePassarSemErros()
    {
        // CT-CON-011: Cadastrar contato com telefone fixo em formato válido
        // Arranjo
        Contato contato = new Contato(
            nome: "Ana Silva",
            email: "ana@email.com",
            telefone: "(49) 3333-0000",
            cargo: null,
            empresa: null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
    }

    [TestMethod]
    public void Validar_ComTelefoneCelularValido_DevePassarSemErros()
    {
        // CT-CON-012: Cadastrar contato com telefone celular em formato válido
        // Arranjo
        Contato contato = new Contato(
            nome: "Ana Silva",
            email: "ana@email.com",
            telefone: "(49) 99999-0001",
            cargo: null,
            empresa: null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
    }

    #endregion

    #region Testes de Validação no Cadastro (Cenários Negativos - Limites e Obrigatoriedade)

    [TestMethod]
    public void Validar_ComCamposObrigatoriosEmBranco_DeveRetornarErros()
    {
        // CT-CON-003: Cadastrar contato com campos obrigatórios em branco
        // Arranjo
        Contato contato = new Contato(
            nome: string.Empty,
            email: string.Empty,
            telefone: string.Empty,
            cargo: null,
            empresa: null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(3, erros.Count);
        Assert.IsTrue(erros.Contains("O campo \"Nome\" deve conter entre 2 e 100 caracteres."));
        Assert.IsTrue(erros.Contains("O campo \"E-mail\" deve conter um endereço de e-mail válido."));
        Assert.IsTrue(erros.Contains("O campo \"Telefone\" deve estar no formato (XX) XXXX-XXXX ou (XX) XXXXX-XXXX."));
    }

    [TestMethod]
    public void Validar_ComNomeAbaixoDoMinimo_DeveRetornarErro()
    {
        // CT-CON-004: Cadastrar contato com nome abaixo do mínimo (1 caractere)
        // Arranjo
        Contato contato = new Contato(
            nome: "A",
            email: "ana@email.com",
            telefone: "(49) 99999-0001",
            cargo: null,
            empresa: null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Nome\" deve conter entre 2 e 100 caracteres.", erros.First());
    }

    [TestMethod]
    public void Validar_ComNomeAcimaDoMaximo_DeveRetornarErro()
    {
        // CT-CON-007: Cadastrar contato com nome acima do máximo (101 caracteres)
        // Arranjo
        Contato contato = new Contato(
            nome: new string('A', 101),
            email: "ana@email.com",
            telefone: "(49) 99999-0001",
            cargo: null,
            empresa: null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Nome\" deve conter entre 2 e 100 caracteres.", erros.First());
    }

    #endregion

    #region Testes de Formato (E-mail e Telefone)

    [TestMethod]
    public void Validar_ComEmailFormatoInvalido_DeveRetornarErro()
    {
        // CT-CON-008: Cadastrar contato com e-mail em formato inválido
        // Arranjo
        Contato contato = new Contato(
            nome: "Ana Silva",
            email: "emailinvalido.com",
            telefone: "(49) 99999-0001",
            cargo: null,
            empresa: null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"E-mail\" deve conter um endereço de e-mail válido.", erros.First());
    }

    [TestMethod]
    public void Validar_ComEmailSemDominio_DeveRetornarErro()
    {
        // CT-CON-009: Cadastrar contato com e-mail sem domínio
        // Arranjo
        Contato contato = new Contato(
            nome: "Ana Silva",
            email: "ana@",
            telefone: "(49) 99999-0001",
            cargo: null,
            empresa: null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"E-mail\" deve conter um endereço de e-mail válido.", erros.First());
    }

    [TestMethod]
    public void Validar_ComTelefoneFormatoInvalido_DeveRetornarErro()
    {
        // CT-CON-013: Cadastrar contato com telefone em formato inválido
        // Arranjo
        Contato contato = new Contato(
            nome: "Ana Silva",
            email: "ana@email.com",
            telefone: "999990001",
            cargo: null,
            empresa: null
        );

        // Ação
        List<string> erros = contato.Validar();

        // Asserção
        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Telefone\" deve estar no formato (XX) XXXX-XXXX ou (XX) XXXXX-XXXX.", erros.First());
    }

    #endregion

    #region Testes de Atualização/Edição

    [TestMethod]
    public void Atualizar_ComDadosValidos_DeveAtualizarAsPropriedadesEPassarNaValidacao()
    {
        // CT-CON-015: Editar contato com dados válidos
        // Arranjo
        Contato contatoOriginal = new Contato(
            nome: "Ana Silva",
            email: "ana@email.com",
            telefone: "(49) 99999-0001",
            cargo: "Desenvolvedora",
            empresa: "Empresa X"
        );

        Contato contatoAtualizado = new Contato(
            nome: "Ana Silva Santos",
            email: "ana.santos@email.com",
            telefone: "(49) 98888-0002",
            cargo: "Tech Lead",
            empresa: "Empresa Y"
        );

        // Ação
        contatoOriginal.Atualizar(contatoAtualizado);
        List<string> erros = contatoOriginal.Validar();

        // Asserção
        Assert.AreEqual(0, erros.Count);
        Assert.AreEqual("Ana Silva Santos", contatoOriginal.Nome);
        Assert.AreEqual("ana.santos@email.com", contatoOriginal.Email);
        Assert.AreEqual("(49) 98888-0002", contatoOriginal.Telefone);
        Assert.AreEqual("Tech Lead", contatoOriginal.Cargo);
        Assert.AreEqual("Empresa Y", contatoOriginal.Empresa);
    }

    #endregion
}
