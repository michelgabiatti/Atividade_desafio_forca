using System.Security.Cryptography;

namespace AtividadeForca.ConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        string palavraAleatoria = ObterPalavraAleatoria();
    }
    static string ObterPalavraAleatoria()
    {
        Dictionary<int, string> opcoes = new()
    {
        {0, "ABACATE"},
        {1, "ABACAXI"},
        {2, "ACEROLA"},
        {3, "AÇAÍ"},
        {4, "ARAÇÁ"},
        {5, "ABACATE"},
        {6, "BACABA"},
        {7, "BACURI"},
        {8, "BANANA"},
        {9, "CAJÁ"},
        {10, "CAJÚ"},
        {11, "CARAMBOLA"},
        {12, "CUPUAÇU"},
        {13, "GRAVIOLA"},
        {14, "GOIABA"},
        {15, "JABUTICABA"},
        {16, "JENIPAPO"},
        {17, "MAÇÃ"},
        {18, "MANGABA"},
        {19, "MANGA"},
        {20, "MARACUJÁ"},
        {21, "MURICI"},
        {22, "PEQUI"},
        {23, "PITANGA"},
        {24, "PITAY"},
        {25, "SAPOTI"},
        {26, "TANGERINA"},
        {27, "UMBU"},
        {28, "UVA"},
        {29, "UVAIA"}
    };

        int numeroAleatorio = RandomNumberGenerator.GetInt32(opcoes.Count);

        return opcoes[numeroAleatorio];
    }

    static char? ObterPalavra()
    {
        Console.WriteLine("------------------------------");
        Console.WriteLine("Digite uma letra ou palavra");
        Console.WriteLine("------------------------------");
        Console.Write(">");
        string? entrada = Console.ReadLine();

        while (!string.IsNullOrWhiteSpace(entrada))
        {
            entrada = entrada.Trim().ToUpperInvariant();
            char letra = entrada[0];

            ValidarPalavra(letra);

            Console.Clear();
            Console.WriteLine("------------------------------");
            Console.WriteLine("Digite uma letra ou palavra");
            Console.WriteLine("------------------------------");
            Console.Write(">");
            entrada = Console.ReadLine();
        }
    }
    static bool ValidarPalavra(char letra)
    {
        return false;
    }

    static bool verificarAcerto()
    {

    }
}