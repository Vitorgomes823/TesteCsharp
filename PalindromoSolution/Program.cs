using PalindromoSolution;

Console.WriteLine("=== Verificador de Palíndromos ===");
Console.WriteLine("Digite 'sair' para encerrar\n");

while (true)
{
    Console.Write("Digite uma palavra ou frase: ");
    string input = Console.ReadLine();

    if (string.Equals(input, "sair", StringComparison.OrdinalIgnoreCase))
    {
        Console.WriteLine("\nEncerrando...");
        break;
    }

    try
    {
        bool resultado = PalindromoChecker.EhPalindromo(input);

        if (resultado)
        {
            Console.WriteLine("✅ É um palíndromo!\n");
        }
        else
        {
            Console.WriteLine("❌ Não é um palíndromo.\n");
        }
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"⚠️  ERRO: {ex.Message}\n");
    }
}
