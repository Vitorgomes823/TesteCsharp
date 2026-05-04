using System;
using System.Globalization;
using System.Text;

namespace PalindromoSolution;

/// <summary>
/// Verificador de palíndromos com normalização de texto e algoritmo O(n).
/// </summary>
public static class PalindromoChecker
{
    /// <summary>
    /// Verifica se uma string é um palíndromo, ignorando espaços,
    /// caracteres especiais, pontuação, acentos e diferenças de case.
    /// </summary>
    /// <param name="texto">Texto a ser verificado</param>
    /// <returns>True se for palíndromo, False caso contrário</returns>
    /// <exception cref="ArgumentException">
    /// Lançada quando o input é nulo, vazio ou contém apenas espaços,
    /// com mensagem instrutiva para o usuário.
    /// </exception>
    public static bool EhPalindromo(string texto)
    {
        ValidarEntrada(texto);
        string normalizado = NormalizarTexto(texto);

        if (normalizado.Length == 0)
        {
            throw new ArgumentException(
                "O texto não contém letras ou números válidos. Por favor, forneça uma palavra ou frase com conteúdo alfabético ou numérico."
            );
        }

        return VerificarPalindromo(normalizado);
    }

    private static void ValidarEntrada(string texto)
    {
        if (texto is null)
        {
            throw new ArgumentException(
                "O valor não pode ser nulo. Por favor, forneça uma palavra ou frase para verificar."
            );
        }

        if (texto.Length == 0)
        {
            throw new ArgumentException(
                "O texto não pode estar vazio. Por favor, digite uma palavra ou frase."
            );
        }

        if (texto.Trim().Length == 0)
        {
            throw new ArgumentException(
                "O texto contém apenas espaços. Por favor, forneça uma palavra ou frase com conteúdo."
            );
        }
    }

    private static string NormalizarTexto(string texto)
    {
        var resultado = new StringBuilder(texto.Length);

        string semAcentos = RemoverAcentos(texto);

        foreach (char c in semAcentos)
        {
            if (char.IsLetterOrDigit(c))
            {
                resultado.Append(char.ToLowerInvariant(c));
            }
        }

        return resultado.ToString();
    }

    private static string RemoverAcentos(string texto)
    {
        string normalizado = texto.Normalize(NormalizationForm.FormD);
        var resultado = new StringBuilder(texto.Length);

        foreach (char c in normalizado)
        {
            UnicodeCategory categoria = char.GetUnicodeCategory(c);
            if (categoria != UnicodeCategory.NonSpacingMark)
            {
                resultado.Append(c);
            }
        }

        return resultado.ToString();
    }

    private static bool VerificarPalindromo(string texto)
    {
        if (texto.Length <= 1)
        {
            return true;
        }

        int esquerda = 0;
        int direita = texto.Length - 1;

        while (esquerda < direita)
        {
            if (texto[esquerda] != texto[direita])
            {
                return false;
            }

            esquerda++;
            direita--;
        }

        return true;
    }
}
