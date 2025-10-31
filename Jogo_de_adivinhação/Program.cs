using System;

class Program
{
    static void Main()
    {
        bool jogarNovamente = true;

        while (jogarNovamente)
        {
            JogarAdivinhacao();

            Console.WriteLine("\n🎮 Quer jogar de novo? (S/N): ");
            string resposta = Console.ReadLine().ToUpper();
            jogarNovamente = (resposta == "S" || resposta == "SIM");
        }

        Console.WriteLine("\n Obrigado por jogar! Até a próxima!");
    }

    static void JogarAdivinhacao()
    {
        Console.Clear();
        MostrarTitulo();

        // Escolher dificuldade
        Console.WriteLine("Escolha a dificuldade:");
        Console.WriteLine("1 -  Fácil (1 a 50)");
        Console.WriteLine("2 -  Médio (1 a 100)");
        Console.WriteLine("3 -  Difícil (1 a 200)");
        Console.Write("\nSua escolha: ");

        int dificuldade = int.Parse(Console.ReadLine());
        int numeroMaximo = 50;
        int tentativasMaximas = 10;

        // Definir dificuldade
        if (dificuldade == 1)
        {
            numeroMaximo = 50;
            tentativasMaximas = 10;
        }
        else if (dificuldade == 2)
        {
            numeroMaximo = 100;
            tentativasMaximas = 12;
        }
        else if (dificuldade == 3)
        {
            numeroMaximo = 200;
            tentativasMaximas = 15;
        }

        // Computador escolhe um número aleatório
        Random random = new Random();
        int numeroSecreto = random.Next(1, numeroMaximo + 1);
        int tentativas = 0;
        bool acertou = false;
        int pontos = 1000;

        Console.Clear();
        Console.WriteLine($"\n Pensei em um número entre 1 e {numeroMaximo}!");
        Console.WriteLine($" Você tem {tentativasMaximas} tentativas!");
        Console.WriteLine($" Pontuação inicial: {pontos} pontos\n");

        // Loop do jogo
        while (tentativas < tentativasMaximas && !acertou)
        {
            tentativas++;
            Console.WriteLine($"═══════════════════════════════");
            Console.WriteLine($" Tentativa {tentativas} de {tentativasMaximas}");
            Console.Write("Digite seu palpite: ");

            string entrada = Console.ReadLine();

            // Verifica se digitou um número válido
            if (!int.TryParse(entrada, out int palpite))
            {
                Console.WriteLine(" Digite apenas números!");
                tentativas--; // Não conta como tentativa
                continue;
            }

            // Verifica se está no intervalo
            if (palpite < 1 || palpite > numeroMaximo)
            {
                Console.WriteLine($" Digite um número entre 1 e {numeroMaximo}!");
                tentativas--; // Não conta como tentativa
                continue;
            }

            // Diminui pontos a cada tentativa
            pontos -= 50;

            // Verifica o palpite
            if (palpite == numeroSecreto)
            {
                acertou = true;
                MostrarVitoria(tentativas, pontos);
            }
            else if (palpite < numeroSecreto)
            {
                int diferenca = numeroSecreto - palpite;

                if (diferenca <= 5)
                {
                    Console.WriteLine(" QUENTE! O número é um pouquinho MAIOR!");
                }
                else if (diferenca <= 15)
                {
                    Console.WriteLine(" Está perto! O número é MAIOR!");
                }
                else
                {
                    Console.WriteLine(" FRIO! O número é muito MAIOR!");
                }
            }
            else // palpite > numeroSecreto
            {
                int diferenca = palpite - numeroSecreto;

                if (diferenca <= 5)
                {
                    Console.WriteLine(" QUENTE! O número é um pouquinho MENOR!");
                }
                else if (diferenca <= 15)
                {
                    Console.WriteLine(" Está perto! O número é MENOR!");
                }
                else
                {
                    Console.WriteLine(" FRIO! O número é muito MENOR!");
                }
            }

            // Mostra tentativas restantes
            if (!acertou && tentativas < tentativasMaximas)
            {
                int restantes = tentativasMaximas - tentativas;
                Console.WriteLine($" Tentativas restantes: {restantes}");
                Console.WriteLine($" Pontos atuais: {pontos}");
            }
        }

        // Se não acertou
        if (!acertou)
        {
            MostrarDerrota(numeroSecreto);
        }
    }

    static void MostrarTitulo()
    {
        Console.WriteLine("╔═══════════════════════════════════════╗");
        Console.WriteLine("║                                       ║");
        Console.WriteLine("║         JOGO DA ADIVINHAÇÃO           ║");
        Console.WriteLine("║                                       ║");
        Console.WriteLine("╚═══════════════════════════════════════╝");
        Console.WriteLine();
    }

    static void MostrarVitoria(int tentativas, int pontos)
    {

        Console.WriteLine("║                           ║");
        Console.WriteLine("║    PARABÉNS! ACERTOU!    ║");
        Console.WriteLine("║                           ║");
        Console.WriteLine($"\n Estatísticas:");
        Console.WriteLine($"   • Tentativas usadas: {tentativas}");
        Console.WriteLine($"   • Pontuação final: {pontos} pontos");

        // Classificação
        if (tentativas <= 3)
        {
            Console.WriteLine($"   • Classificação:  GÊNIO!");
        }
        else if (tentativas <= 6)
        {
            Console.WriteLine($"   • Classificação:  EXPERT!");
        }
        else if (tentativas <= 9)
        {
            Console.WriteLine($"   • Classificação:  BOM!");
        }
        else
        {
            Console.WriteLine($"   • Classificação: Conseguiu!");
        }
    }

    static void MostrarDerrota(int numeroSecreto)
    {

        Console.WriteLine("║                        ║");
        Console.WriteLine("║     GAME OVER!       ║");
        Console.WriteLine("║                        ║");
        Console.WriteLine($"\n O número secreto era: {numeroSecreto}");
        Console.WriteLine("   Mais sorte na próxima vez!");
    }
}