using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace AtividadeForca.ConsoleApp;

class Program
{
    static void Main(string[] args)
    {
        string dificuldade = SelecionaDificuldade();
        string palavraAleatoria = ObterPalavraAleatoria(dificuldade);
        bool ExecutarNovamente = ExecutarRodada(palavraAleatoria);

        while (ExecutarNovamente)
        {
            dificuldade = SelecionaDificuldade();
            palavraAleatoria = ObterPalavraAleatoria(dificuldade);
            ExecutarNovamente = ExecutarRodada(palavraAleatoria);
        }

        MostrarMensagemDeDespidida();
    }
    static string SelecionaDificuldade()
    {
        while (true)
        {
            Console.WriteLine("------------------------------");
            Console.WriteLine("Selecione a dificuldade:");
            Console.WriteLine("------------------------------");
            Console.WriteLine("F - facil (Animais)");
            Console.WriteLine("M - medio (Frutas)");
            Console.WriteLine("H - dificil (Paises)");
            Console.WriteLine("------------------------------");
            string? opcao = Console.ReadLine();
            opcao = opcao?.Trim().ToUpperInvariant();

            if (opcao == "F")
                return "facil";

            if (opcao == "M")
                return "medio";

            if (opcao == "H")
                return "dificil";

            Console.WriteLine("Opcao Invalida tente de novo");
        }
    }
    static string ObterPalavraAleatoria(string dificuldade)
    {
        Dictionary<int, string> facil = new()
    {
        {0, "CACHORRO"},
        {1, "GATO"},
        {2, "ELEFANTE"},
        {3, "GIRAFA"},
        {4, "LEÃO"},
        {5, "TIGRE"},
        {6, "BABUINO"},
        {7, "ZEBRA"},
        {8, "PEIXE"},
        {9, "LAGARTO"},
        {10, "OVELHO"},
        {11, "HIPOPOTAMO"},
        {12, "RINOCERONTE"},
        {13, "GAIVOTA"},
        {14, "PANDA"},
        {15, "LOBO"},
        {16, "JABUTI"},
        {17, "RAPOSA"},
        {18, "COBRA"},
        {19, "RATO"},
        {20, "GORILA"},
        {21, "GANGURU"},
        {22, "BALEIA"},
        {23, "TUBARÃO"},
        {24, "LAGARTIXA"},
        {25, "FALCÃO"},
        {26, "POLVO"},
        {27, "ORNITORRINCO"},
        {28, "CAMELEÃO"},
        {29, "VACA"}
    };
        Dictionary<int, string> medio = new()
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
        Dictionary<int, string> dificil = new()
    {
        {0, "BRASIL"},
        {1, "ARGENTINA"},
        {2, "CHILE"},
        {3, "PORTUGUAL"},
        {4, "URUGUAI"},
        {5, "PARAGUAI"},
        {6, "BOLIVIA"},
        {7, "PERU"},
        {8, "COLôMBIA"},
        {9, "VENEZUELA"},
        {10, "EQUADOR"},
        {11, "CANADÁ"},
        {12, "ESTADOS UNIDOS"},
        {13, "MÉXICO"},
        {14, "ESPANHA"},
        {15, "FRANÇA"},
        {16, "ITÁLIA"},
        {17, "ALEMANHA"},
        {18, "INGLATERA"},
        {19, "IRLANDA"},
        {20, "NORUEGA"},
        {21, "SUÉCIA"},
        {22, "FINLâNDIA"},
        {23, "RÚSSIA"},
        {24, "JAPÃO"},
        {25, "ÍNDIA"},
        {26, "AUSTRÁLIA"},
        {27, "EGITO"},
        {28, "ÁFRICA DO SUL"},
        {29, "CHINA"}
    };

        int numeroAleatorio = RandomNumberGenerator.GetInt32(30);

        if (dificuldade == "facil")
            return facil[numeroAleatorio];

        else if (dificuldade == "medio")
            return medio[numeroAleatorio];

        else
            return dificil[numeroAleatorio];
    }
    static string ObterPalavra(List<string> palavrasUsadas)
    {
        Console.WriteLine("Digite uma palavra ou letra");
        Console.WriteLine("------------------------------");
        Console.Write(">");
        string? entrada = RemoverAcentos(Console.ReadLine()?.Trim().ToUpperInvariant() ?? string.Empty);

        while (!ValidarPalavra(entrada, palavrasUsadas))
        {
            Console.Clear();
            Console.WriteLine("------------------------------");
            Console.WriteLine($"ERRO o que foi digitado nao e uma palavra ou {entrada} ja foi digitado antes");
            Console.WriteLine("------------------------------");
            Console.WriteLine("Digite uma palavra valida");
            Console.WriteLine("------------------------------");
            Console.WriteLine("Se desejar ver a lista de letras e palavras digitadas digite \"Lista\"");
            Console.WriteLine("------------------------------");
            Console.Write(">");
            entrada = RemoverAcentos(Console.ReadLine()?.Trim().ToUpperInvariant() ?? string.Empty);

            if (entrada == "LISTA")
            {
                foreach (string p in palavrasUsadas)
                {
                    Console.Write(p + ", ");
                }
                Console.ReadLine();
            }
        }

        return entrada;
    }
    static bool ValidarPalavra(string? palavra, List<string> palarvasUsadas)
    {
        if (string.IsNullOrEmpty(palavra))
            return false;

        for (int i = 0; i < palavra.Length; i++)
            if (char.IsDigit(palavra[i]))
                return false;

        for (int i = 0; i < palarvasUsadas.Count; i++)
            if (palarvasUsadas[i] == palavra)
                return false;

        return true;
    }
    static bool VerificarAcerto(string palavra, string palavraAleatoria)
    {
        if (palavra.Length == 1)
        {
            for (int i = 0; i < palavraAleatoria.Length; i++)
            {
                if (NormalizarLetra(palavraAleatoria[i]) == palavra[0])
                    return true;
            }
            return false;
        }
        else
        {
            if (RemoverAcentos(palavraAleatoria) == palavra)
                return true;

            return false;
        }
    }
    static void MostrarResultado(int qtdErros, string palavraSecreta)
    {
        Console.Clear();
        Console.WriteLine("------------------------------");
        Console.WriteLine(palavraSecreta);
        Console.WriteLine("------------------------------");

        DesenharForca(qtdErros);
        Console.ReadLine();
    }
    static void DesenharForca(int quantidadeErros)
    {

        if (quantidadeErros == 0)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }

        else if (quantidadeErros == 1)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |         o        ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }

        else if (quantidadeErros == 2)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |         o        ");
            Console.WriteLine(@" |         |        ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }

        else if (quantidadeErros == 3)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |         o        ");
            Console.WriteLine(@" |        /|        ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }

        else if (quantidadeErros == 4)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |         o        ");
            Console.WriteLine(@" |        /|\       ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }

        else if (quantidadeErros == 5)
        {
            Console.WriteLine(@" ___________        ");
            Console.WriteLine(@" |/        |        ");
            Console.WriteLine(@" |         o        ");
            Console.WriteLine(@" |        /|\       ");
            Console.WriteLine(@" |        / \       ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@" |                  ");
            Console.WriteLine(@"_|____              ");
        }
    }
    static string ObterPalavraSecreta(string palavraAleatoria, string palavra, string palavraSecreta)
    {
        char[] caracteres = palavraSecreta.ToCharArray();

        if (palavra.Length == 1)
        {
            for (int i = 0; i < palavraAleatoria.Length; i++)
            {
                if (NormalizarLetra(palavraAleatoria[i]) == palavra[0])
                    caracteres[i] = palavraAleatoria[i];

                else if (NormalizarLetra(palavraAleatoria[i]) == ' ')
                    caracteres[i] = palavraAleatoria[i];

            }
        }
        else
        {
            if (palavra == palavraAleatoria)
                return palavraAleatoria;
        }
        return new string(caracteres);
    }
    static bool ExecutarRodada(string palavraAleatoria)
    {
        int numeroDeErros = 0;
        int numeroDeRodadas = 1;
        List<string> palavrasUsadas = new();
        string palavraSecreta = new('_', palavraAleatoria.Length);

        while (numeroDeErros != 5 && palavraSecreta != palavraAleatoria)
        {
            Console.Clear();
            Console.WriteLine("------------------------------");
            Console.WriteLine("Voce esta na rodada " + numeroDeRodadas);
            Console.WriteLine("------------------------------");
            Console.WriteLine("A quntidade de erros foi de " + numeroDeErros);
            Console.WriteLine("------------------------------");
            Console.WriteLine(palavraSecreta);
            Console.WriteLine("------------------------------");

            string palavraDoUsuario = ObterPalavra(palavrasUsadas);
            palavrasUsadas.Add(palavraDoUsuario);

            palavraSecreta = ObterPalavraSecreta(palavraAleatoria, palavraDoUsuario, palavraSecreta);

            bool acertou = VerificarAcerto(palavraDoUsuario, palavraAleatoria);
            if (acertou == false)
                numeroDeErros++;

            MostrarResultado(numeroDeErros, palavraSecreta);

            numeroDeRodadas++;
        }

        Console.Clear();
        if (numeroDeErros == 5)
            MostrarMensagemDeDerrota(palavraAleatoria);

        else if (palavraSecreta == palavraAleatoria)
            MostrarMensagemDeVitoria();

        string? desejaContinuar = Console.ReadLine();
        desejaContinuar = desejaContinuar?.Trim().ToUpperInvariant();

        if (desejaContinuar == "S")
            return true;

        else
            return false;
    }
    static void MostrarMensagemDeDespidida()
    {
        Console.WriteLine("------------------------------");
        Console.WriteLine("Muito obrigado por testar meu projeto");
        Console.WriteLine("------------------------------");
    }
    static void MostrarMensagemDeVitoria()
    {
        Console.WriteLine("------------------------------");
        Console.WriteLine("voce ganhou!!! meus parabens");
        Console.WriteLine("------------------------------");
        Console.WriteLine("deseja jogar novamente s/N");
        Console.WriteLine("------------------------------");
    }
    static void MostrarMensagemDeDerrota(string resposta)
    {
        Console.WriteLine("------------------------------");
        Console.WriteLine(resposta);
        Console.WriteLine("------------------------------");
        Console.WriteLine("voce Perdeu, tente novamente");
        Console.WriteLine("------------------------------");
        Console.WriteLine("deseja jogar novamente s/N");
        Console.WriteLine("------------------------------");
    }
    static char NormalizarLetra(char letra)
    {
        string valor = RemoverAcentos(letra.ToString().ToUpperInvariant());
        return valor[0];
    }
    static string RemoverAcentos(string texto)
    {
        string normalized = texto.Normalize(NormalizationForm.FormD);
        var builder = new System.Text.StringBuilder();

        foreach (char ch in normalized)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                builder.Append(ch);
        }

        return builder.ToString();
    }
}
