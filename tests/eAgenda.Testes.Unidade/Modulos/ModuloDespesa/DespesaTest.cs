using eAgenda.Dominio.Modulos.ModuloCategoria;
using eAgenda.Dominio.Modulos.ModuloDespesa;

namespace eAgenda.Testes.Unidade.Modulos.ModuloDespesa;

[TestClass]
public sealed class DespesaTests
{
    #region Testes de Validação no Cadastro (Cenários Positivos)

    [TestMethod]
    public void Validar_ComDadosValidos_DevePassarSemErros()
    {
        // CT-DES-001: Cadastrar despesa com dados válidos e uma categoria
        List<Categoria> categorias = [new Categoria("Alimentação")];
        Despesa despesa = new Despesa("Almoço de negócios", DateTime.Now, 50.00m, FormaPagamento.AVista, categorias);

        List<string> erros = despesa.Validar();

        Assert.AreEqual(0, erros.Count);
    }

    [TestMethod]
    public void Validar_ComDescricaoNoLimiteMaximo_DevePassarSemErros()
    {
        // CT-DES-006: Cadastrar despesa com descrição no limite máximo (100 caracteres)
        List<Categoria> categorias = [new Categoria("Trabalho")];
        Despesa despesa = new Despesa(new string('A', 100), DateTime.Now, 100.00m, FormaPagamento.Debito, categorias);

        List<string> erros = despesa.Validar();

        Assert.AreEqual(0, erros.Count);
    }

    [TestMethod]
    public void Validar_ComValorDecimalDuasCasas_DevePassarSemErros()
    {
        // CT-DES-010: Cadastrar despesa com valor decimal (duas casas)
        List<Categoria> categorias = [new Categoria("Mercado")];
        Despesa despesa = new Despesa("Mercado", DateTime.Now, 125.50m, FormaPagamento.Credito, categorias);

        List<string> erros = despesa.Validar();

        Assert.AreEqual(0, erros.Count);
    }

    #endregion

    #region Testes de Validação no Cadastro (Cenários Negativos)

    [TestMethod]
    public void Validar_ComDescricaoAbaixoDoMinimo_DeveRetornarErro()
    {
        // CT-DES-005: Cadastrar despesa com descrição abaixo do mínimo (1 caractere)
        List<Categoria> categorias = [new Categoria("Outros")];
        Despesa despesa = new Despesa("A", DateTime.Now, 50.00m, FormaPagamento.AVista, categorias);

        List<string> erros = despesa.Validar();

        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Descrição\" deve conter entre 2 e 100 caracteres.", erros.First());
    }

    [TestMethod]
    public void Validar_ComValorIgualAZeroOuNegativo_DeveRetornarErro()
    {
        // CT-DES-008 / CT-DES-009: Cadastrar despesa com valor <= 0
        List<Categoria> categorias = [new Categoria("Outros")];
        Despesa despesa = new Despesa("Combustível", DateTime.Now, 0m, FormaPagamento.AVista, categorias);

        List<string> erros = despesa.Validar();

        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("O campo \"Valor\" deve ser maior que zero.", erros.First());
    }

    [TestMethod]
    public void Validar_SemCategorias_DeveRetornarErro()
    {
        // CT-DES-011: Cadastrar despesa sem nenhuma categoria vinculada
        Despesa despesa = new Despesa("Combustível", DateTime.Now, 100.00m, FormaPagamento.AVista, []);

        List<string> erros = despesa.Validar();

        Assert.AreEqual(1, erros.Count);
        Assert.AreEqual("Selecione ao menos uma categoria.", erros.First());
    }

    #endregion

    #region Testes de Atualização e Categorias

    [TestMethod]
    public void Atualizar_ComDadosValidos_DeveAtualizarPropriedades()
    {
        // CT-DES-014: Editar despesa alterando valor e categorias
        List<Categoria> categoriasIniciais = [new Categoria("Alimentação")];
        Despesa original = new Despesa("Jantar", DateTime.Now, 100.00m, FormaPagamento.Debito, categoriasIniciais);

        List<Categoria> categoriasAtualizadas = [new Categoria("Lazer")];
        Despesa atualizada = new Despesa("Jantar de Negócios", DateTime.Now, 150.00m, FormaPagamento.Credito, categoriasAtualizadas);

        original.Atualizar(atualizada);

        Assert.AreEqual("Jantar de Negócios", original.Descricao);
        Assert.AreEqual(150.00m, original.Valor);
        Assert.AreEqual(FormaPagamento.Credito, original.FormaPagamento);
        Assert.AreEqual(categoriasAtualizadas, original.Categorias);
    }

    #endregion
}
