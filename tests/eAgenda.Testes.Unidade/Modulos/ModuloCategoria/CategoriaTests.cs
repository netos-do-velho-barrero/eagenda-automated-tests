using eAgenda.Dominio.Modulos.ModuloCategoria;

namespace eAgenda.Testes.Unidade.Modulos.ModuloCategoria;

[TestClass]
public sealed class CategoriaTests
{
#region Testes de Validação no Cadastro (Cenários Positivos)

[TestMethod]
public void Validar_ComDadosValidos_DevePassarSemErros()
{
    // CT-CAT-001: Cadastrar categoria com dados válidos
    // Arranjo
    Categoria categoria = new Categoria(
        titulo: "Despesas de Trabalho"
    );

    // Ação
    List<string> erros = categoria.Validar();

    // Asserção
    Assert.AreEqual(0, erros.Count);
}

[TestMethod]
public void Validar_ComTituloNoLimiteMinimo_DevePassarSemErros()
{
    // CT-CAT-004: Cadastrar categoria com título no limite mínimo (2 caracteres)
    // Arranjo
    Categoria categoria = new Categoria(
        titulo: "TI"
    );

    // Ação
    List<string> erros = categoria.Validar();

    // Asserção
    Assert.AreEqual(0, erros.Count);
}

[TestMethod]
public void Validar_ComTituloNoLimiteMaximo_DevePassarSemErros()
{
    // CT-CAT-005: Cadastrar categoria com título no limite máximo (100 caracteres)
    // Arranjo
    Categoria categoria = new Categoria(
        titulo: new string('A', 100)
    );

    // Ação
    List<string> erros = categoria.Validar();

    // Asserção
    Assert.AreEqual(0, erros.Count);
}

#endregion

#region Testes de Validação no Cadastro (Cenários Negativos - Limites e Obrigatoriedade)

[TestMethod]
public void Validar_SemTitulo_DeveRetornarErro()
{
    // CT-CAT-002: Cadastrar categoria sem informar o título
    // Arranjo
    Categoria categoria = new Categoria(
        titulo: string.Empty
    );

    // Ação
    List<string> erros = categoria.Validar();

    // Asserção
    Assert.AreEqual(1, erros.Count);
    Assert.AreEqual("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros.First());
}

[TestMethod]
public void Validar_ComTituloAbaixoDoMinimo_DeveRetornarErro()
{
    // CT-CAT-003: Cadastrar categoria com título abaixo do mínimo (1 caractere)
    // Arranjo
    Categoria categoria = new Categoria(
        titulo: "A"
    );

    // Ação
    List<string> erros = categoria.Validar();

    // Asserção
    Assert.AreEqual(1, erros.Count);
    Assert.AreEqual("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros.First());
}

[TestMethod]
public void Validar_ComTituloAcimaDoMaximo_DeveRetornarErro()
{
    // CT-CAT-006: Cadastrar categoria com título acima do máximo (101 caracteres)
    // Arranjo
    Categoria categoria = new Categoria(
        titulo: new string('A', 101)
    );

    // Ação
    List<string> erros = categoria.Validar();

    // Asserção
    Assert.AreEqual(1, erros.Count);
    Assert.AreEqual("O campo \"Título\" deve conter entre 2 e 100 caracteres.", erros.First());
}

#endregion

#region Testes de Atualização/Edição

[TestMethod]
public void Atualizar_ComDadosValidos_DeveAtualizarAsPropriedadesEPassarNaValidacao()
{
    // CT-CAT-008: Editar categoria com dados válidos
    // Arranjo
    Categoria categoriaOriginal = new Categoria(
        titulo: "Alimentação"
    );

    Categoria categoriaAtualizada = new Categoria(
        titulo: "Alimentação e Mercado"
    );

    // Ação
    categoriaOriginal.Atualizar(categoriaAtualizada);
    List<string> erros = categoriaOriginal.Validar();

    // Asserção
    Assert.AreEqual(0, erros.Count);
    Assert.AreEqual("Alimentação e Mercado", categoriaOriginal.Titulo);
}

#endregion
}
