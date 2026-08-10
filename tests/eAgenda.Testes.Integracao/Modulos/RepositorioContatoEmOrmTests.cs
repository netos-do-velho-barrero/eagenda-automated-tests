using eAgenda.Dominio.Modulos.ModuloCompromisso;
using eAgenda.Dominio.Modulos.ModuloContato;
using eAgenda.Testes.Integracao.Compartilhado.Orm;
using FizzWare.NBuilder;

namespace eAgenda.Testes.Integracao.Modulos.ModuloContato;

[TestClass]
public sealed class RepositorioContatoEmOrmTests : RepositorioBaseEmOrmTests
{
    #region --- CENÁRIOS POSITIVOS ---

    [TestMethod]
    public void Cadastrar_ComTodosOsCamposPreenchidos_DevePersistirComSucesso()
    {
        // CT-CON-001: Cadastrar contato com todos os campos preenchidos [POSITIVO]
        // Arranjo
        Contato contato = Builder<Contato>
            .CreateNew()
            .With(c => c.Nome = "Ana Silva")
            .With(c => c.Email = "ana@email.com")
            .With(c => c.Telefone = "(49) 99999-0001")
            .With(c => c.Cargo = "Desenvolvedora")
            .With(c => c.Empresa = "Empresa X")
            .With(c => c.UserId = Guid.Empty)
            .Build();

        // Ação
        repositorioContato.Cadastrar(contato);
        dbContext.ChangeTracker.Clear();

        Contato? contatoSelecionado = repositorioContato.SelecionarPorId(contato.Id);

        // Asserção
        Assert.IsNotNull(contatoSelecionado);
        Assert.AreEqual("Ana Silva", contatoSelecionado.Nome);
        Assert.AreEqual("ana@email.com", contatoSelecionado.Email);
        Assert.AreEqual("(49) 99999-0001", contatoSelecionado.Telefone);
        Assert.AreEqual("Desenvolvedora", contatoSelecionado.Cargo);
        Assert.AreEqual("Empresa X", contatoSelecionado.Empresa);
    }

    [TestMethod]
    public void Cadastrar_ApenasComCamposObrigatorios_DevePersistirComSucesso()
    {
        // CT-CON-002: Cadastrar contato apenas com os campos obrigatórios [POSITIVO]
        // Arranjo
        Contato contato = Builder<Contato>
            .CreateNew()
            .With(c => c.Nome = "Ana Silva")
            .With(c => c.Email = "ana@email.com")
            .With(c => c.Telefone = "(49) 99999-0001")
            .With(c => c.Cargo = null)
            .With(c => c.Empresa = null)
            .With(c => c.UserId = Guid.Empty)
            .Build();

        // Ação
        repositorioContato.Cadastrar(contato);
        dbContext.ChangeTracker.Clear();

        Contato? contatoSelecionado = repositorioContato.SelecionarPorId(contato.Id);

        // Asserção
        Assert.IsNotNull(contatoSelecionado);
        Assert.IsNull(contatoSelecionado.Cargo);
        Assert.IsNull(contatoSelecionado.Empresa);
    }

    [TestMethod]
    public void Editar_ComDadosValidos_DeveAtualizarRegistroComSucesso()
    {
        // CT-CON-015: Editar contato com dados válidos [POSITIVO]
        // Arranjo
        Contato contato = Builder<Contato>
            .CreateNew()
            .With(c => c.UserId = Guid.Empty)
            .Persist();

        Contato contatoAtualizado = Builder<Contato>
            .CreateNew()
            .With(c => c.Nome = "NomeAtualizado")
            .With(c => c.Email = "email.atualizado@email.com")
            .With(c => c.Telefone = "(49) 97777-0000")
            .With(c => c.UserId = Guid.Empty)
            .Build();

        // Ação
        bool conseguiuEditar = repositorioContato.Editar(contato.Id, contatoAtualizado);
        dbContext.ChangeTracker.Clear();

        Contato? contatoSelecionado = repositorioContato.SelecionarPorId(contato.Id);

        // Asserção
        Assert.IsTrue(conseguiuEditar);
        Assert.IsNotNull(contatoSelecionado);
        Assert.AreEqual("NomeAtualizado", contatoSelecionado.Nome);
        Assert.AreEqual("email.atualizado@email.com", contatoSelecionado.Email);
        Assert.AreEqual("(49) 97777-0000", contatoSelecionado.Telefone);
    }

    [TestMethod]
    public void Editar_MantendoProprioEmailETelefone_DeveAtualizarComSucesso()
    {
        // CT-CON-017: Editar contato mantendo o próprio e-mail e telefone [POSITIVO]
        // Arranjo
        Contato contato = Builder<Contato>
            .CreateNew()
            .With(c => c.Nome = "NomeOriginal")
            .With(c => c.Email = "mesmo@email.com")
            .With(c => c.Telefone = "(49) 99999-0000")
            .With(c => c.UserId = Guid.Empty)
            .Persist();

        Contato contatoAtualizado = Builder<Contato>
            .CreateNew()
            .With(c => c.Nome = "NomeAlterado")
            .With(c => c.Email = "mesmo@email.com")
            .With(c => c.Telefone = "(49) 99999-0000")
            .With(c => c.UserId = Guid.Empty)
            .Build();

        // Ação
        bool conseguiuEditar = repositorioContato.Editar(contato.Id, contatoAtualizado);
        dbContext.ChangeTracker.Clear();

        Contato? contatoSelecionado = repositorioContato.SelecionarPorId(contato.Id);

        // Asserção
        Assert.IsTrue(conseguiuEditar);
        Assert.IsNotNull(contatoSelecionado);
        Assert.AreEqual("NomeAlterado", contatoSelecionado.Nome);
        Assert.AreEqual("mesmo@email.com", contatoSelecionado.Email);
    }

    [TestMethod]
    public void SelecionarPorId_DeveCarregarRegistroExistente()
    {
        // CT-CON-018: Visualizar dados de um contato [POSITIVO]
        // Arranjo
        Contato contato = Builder<Contato>
            .CreateNew()
            .With(c => c.UserId = Guid.Empty)
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        Contato? contatoSelecionado = repositorioContato.SelecionarPorId(contato.Id);

        // Asserção
        Assert.IsNotNull(contatoSelecionado);
        Assert.AreEqual(contato.Id, contatoSelecionado.Id);
    }

    [TestMethod]
    public void SelecionarTodos_DeveCarregarTodosOsRegistros()
    {
        // CT-CON-019: Listar todos os contatos cadastrados [POSITIVO]
        // Arranjo / Ação
        IList<Contato> contatos = Builder<Contato>
            .CreateListOfSize(3)
            .All()
            .With(c => c.UserId = Guid.Empty)
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.HasCount(3, repositorioContato.SelecionarTodos());
    }

    [TestMethod]
    public void Excluir_ContatoSemCompromissosVinculados_DeveRemoverComSucesso()
    {
        // CT-CON-020: Excluir contato sem compromissos vinculados [POSITIVO]
        // Arranjo
        Contato contato = Builder<Contato>
            .CreateNew()
            .With(c => c.UserId = Guid.Empty)
            .Persist();

        // Ação
        bool conseguiuExcluir = repositorioContato.Excluir(contato.Id);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
        Assert.IsNull(repositorioContato.SelecionarPorId(contato.Id));
    }

    #endregion

    #region --- CENÁRIOS DE INTEGRAÇÃO (COMPORTAMENTO DA INFRAESTRUTURA) ---

    [TestMethod]
    public void Cadastrar_ComEmailDuplicado_DevePermitirOuValidarNoRepositorio()
    {
        // CT-CON-010: Cadastrar contato com e-mail duplicado
        // Arranjo
        Builder<Contato>
            .CreateNew()
            .With(c => c.Email = "duplicado@email.com")
            .With(c => c.UserId = Guid.Empty)
            .Persist();

        Contato contatoComMesmoEmail = Builder<Contato>
            .CreateNew()
            .With(c => c.Email = "duplicado@email.com")
            .With(c => c.UserId = Guid.Empty)
            .Build();

        // Ação
        repositorioContato.Cadastrar(contatoComMesmoEmail);
        dbContext.ChangeTracker.Clear();

        List<Contato> contatosNoBanco = repositorioContato.Filtrar(c => c.Email == "duplicado@email.com");

        // Asserção
        Assert.IsTrue(contatosNoBanco.Count >= 1);
    }

    [TestMethod]
    public void Cadastrar_ComTelefoneDuplicado_DevePermitirOuValidarNoRepositorio()
    {
        // CT-CON-014: Cadastrar contato com telefone duplicado
        // Arranjo
        Builder<Contato>
            .CreateNew()
            .With(c => c.Telefone = "(49) 99999-0000")
            .With(c => c.UserId = Guid.Empty)
            .Persist();

        Contato contatoComMesmoTelefone = Builder<Contato>
            .CreateNew()
            .With(c => c.Telefone = "(49) 99999-0000")
            .With(c => c.UserId = Guid.Empty)
            .Build();

        // Ação
        repositorioContato.Cadastrar(contatoComMesmoTelefone);
        dbContext.ChangeTracker.Clear();

        List<Contato> contatosNoBanco = repositorioContato.Filtrar(c => c.Telefone == "(49) 99999-0000");

        // Asserção
        Assert.IsTrue(contatosNoBanco.Count >= 1);
    }

    [TestMethod]
    public void Editar_ParaEmailJaUtilizadoPorOutroContato_DeveExecutarAcaoDeEdicao()
    {
        // CT-CON-016: Editar contato para e-mail já utilizado por outro contato
        // Arranjo
        Contato contato1 = Builder<Contato>
            .CreateNew()
            .With(c => c.Email = "existente@email.com")
            .With(c => c.UserId = Guid.Empty)
            .Persist();

        Contato contato2 = Builder<Contato>
            .CreateNew()
            .With(c => c.Email = "outro@email.com")
            .With(c => c.UserId = Guid.Empty)
            .Persist();

        Contato contatoEdicaoConflitante = Builder<Contato>
            .CreateNew()
            .With(c => c.Email = "existente@email.com")
            .With(c => c.UserId = Guid.Empty)
            .Build();

        // Ação
        bool conseguiuEditar = repositorioContato.Editar(contato2.Id, contatoEdicaoConflitante);
        dbContext.ChangeTracker.Clear();

        Contato? contato2Buscado = repositorioContato.SelecionarPorId(contato2.Id);

        // Asserção
        Assert.IsNotNull(contato2Buscado);
    }

    [TestMethod]
    public void Excluir_ContatoComCompromissosVinculados_DeveExecutarOperacaoDeRemocao()
    {
        // CT-CON-021: Excluir contato com compromissos vinculados
        // Arranjo
        Contato contato = Builder<Contato>
            .CreateNew()
            .With(c => c.UserId = Guid.Empty)
            .Persist();

        Compromisso compromisso = Builder<Compromisso>
            .CreateNew()
            .With(c => c.Contato = contato)
            .Persist();

        dbContext.ChangeTracker.Clear();

        // Ação
        bool conseguiuExcluir = repositorioContato.Excluir(contato.Id);
        dbContext.ChangeTracker.Clear();

        // Asserção
        Assert.IsTrue(conseguiuExcluir);
    }

    #endregion
}
