using System;
using PalindromoSolution;
using Xunit;

namespace PalindromoSolution.Tests;

public class PalindromoCheckerTests
{
    #region Casos Positivos

    [Theory]
    [InlineData("Arara")]
    [InlineData("arara")]
    [InlineData("ARARA")]
    [InlineData("Ovo")]
    [InlineData("ovo")]
    [InlineData("A")]
    [InlineData("aa")]
    public void DeveRetornarTrueParaPalavrasSimplesQueSaoPalindromos(string texto)
    {
        bool resultado = PalindromoChecker.EhPalindromo(texto);
        Assert.True(resultado);
    }

    [Theory]
    [InlineData("Roma me tem amor")]
    [InlineData("Ame o poema")]
    [InlineData("O lobo ama o bolo")]
    [InlineData("A base do teto desaba")]
    [InlineData("Socorram me subi no onibus em marrocos")]
    public void DeveRetornarTrueParaFrasesComEspacosQueSaoPalindromos(string texto)
    {
        bool resultado = PalindromoChecker.EhPalindromo(texto);
        Assert.True(resultado);
    }

    [Theory]
    [InlineData("Arará")]
    [InlineData("Aráara")]
    public void DeveRetornarTrueParaPalindromosComAcentos(string texto)
    {
        bool resultado = PalindromoChecker.EhPalindromo(texto);
        Assert.True(resultado);
    }

    [Theory]
    [InlineData("Roma, me tem amor!")]
    [InlineData("Ame o poema.")]
    [InlineData("O lobo ama o bolo?")]
    [InlineData("Roma me tem amor!!!")]
    public void DeveRetornarTrueParaPalindromosComPontuacao(string texto)
    {
        bool resultado = PalindromoChecker.EhPalindromo(texto);
        Assert.True(resultado);
    }

    [Theory]
    [InlineData("A man, a plan, a canal: Panama")]
    [InlineData("Was it a car or a cat I saw")]
    public void DeveRetornarTrueParaPalindromosEmIngles(string texto)
    {
        bool resultado = PalindromoChecker.EhPalindromo(texto);
        Assert.True(resultado);
    }

    #endregion

    #region Casos Negativos

    [Theory]
    [InlineData("Casa")]
    [InlineData("Hello")]
    [InlineData("World")]
    [InlineData("Palindromo")]
    [InlineData("Teste")]
    [InlineData("CSharp")]
    public void DeveRetornarFalseParaPalavrasQueNaoSaoPalindromos(string texto)
    {
        bool resultado = PalindromoChecker.EhPalindromo(texto);
        Assert.False(resultado);
    }

    [Theory]
    [InlineData("Hello World")]
    [InlineData("Isso nao e um palindromo")]
    [InlineData("Casa de papel")]
    public void DeveRetornarFalseParaFrasesQueNaoSaoPalindromos(string texto)
    {
        bool resultado = PalindromoChecker.EhPalindromo(texto);
        Assert.False(resultado);
    }

    #endregion

    #region Palindromos com Numeros

    [Theory]
    [InlineData("12321")]
    [InlineData("1")]
    [InlineData("22")]
    [InlineData("123321")]
    [InlineData("a1b2b1a")]
    [InlineData("1Arara1")]
    public void DeveRetornarTrueParaPalindromosComNumeros(string texto)
    {
        bool resultado = PalindromoChecker.EhPalindromo(texto);
        Assert.True(resultado);
    }

    [Theory]
    [InlineData("1234")]
    [InlineData("123")]
    [InlineData("10")]
    [InlineData("a1b2c")]
    public void DeveRetornarFalseParaNaoPalindromosComNumeros(string texto)
    {
        bool resultado = PalindromoChecker.EhPalindromo(texto);
        Assert.False(resultado);
    }

    #endregion

    #region Casos de Borda - Excecoes com Mensagens Instrutivas

    [Fact]
    public void DeveLancarArgumentExceptionQuandoInputForNulo()
    {
        var excecao = Assert.Throws<ArgumentException>(() => PalindromoChecker.EhPalindromo(null));
        Assert.Contains("não pode ser nulo", excecao.Message);
        Assert.Contains("forneça uma palavra", excecao.Message);
    }

    [Fact]
    public void DeveLancarArgumentExceptionQuandoInputForStringVazia()
    {
        var excecao = Assert.Throws<ArgumentException>(() => PalindromoChecker.EhPalindromo(""));
        Assert.Contains("não pode estar vazio", excecao.Message);
        Assert.Contains("digite uma palavra", excecao.Message);
    }

    [Theory]
    [InlineData(" ")]
    [InlineData("   ")]
    [InlineData("\t")]
    [InlineData("\n")]
    [InlineData("  \t  ")]
    public void DeveLancarArgumentExceptionQuandoInputContiverApenasEspacos(string texto)
    {
        var excecao = Assert.Throws<ArgumentException>(() => PalindromoChecker.EhPalindromo(texto));
        Assert.Contains("apenas espaços", excecao.Message);
        Assert.Contains("conteúdo", excecao.Message);
    }

    [Theory]
    [InlineData("!!!")]
    [InlineData("...")]
    [InlineData("?")]
    [InlineData("!@#$%")]
    public void DeveLancarArgumentExceptionQuandoInputContiverApenasPontuacao(string texto)
    {
        var excecao = Assert.Throws<ArgumentException>(() => PalindromoChecker.EhPalindromo(texto));
        Assert.Contains("não contém letras ou números", excecao.Message);
        Assert.Contains("alfabético ou numérico", excecao.Message);
    }

    #endregion

    #region Testes de Normalizacao

    [Fact]
    public void DeveIgnorarCaseAoVerificarPalindromo()
    {
        Assert.True(PalindromoChecker.EhPalindromo("ArArA"));
        Assert.True(PalindromoChecker.EhPalindromo("oVo"));
    }

    [Fact]
    public void DeveIgnorarMultiplosEspacosAoVerificarPalindromo()
    {
        Assert.True(PalindromoChecker.EhPalindromo("Roma   me   tem   amor"));
    }

    [Fact]
    public void DeveIgnorarCaracteresEspeciaisEAcentosCombinados()
    {
        Assert.True(PalindromoChecker.EhPalindromo("Róma, me têm amor!!!"));
    }

    #endregion
}
