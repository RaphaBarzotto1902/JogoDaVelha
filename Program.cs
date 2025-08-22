using System;

class JogoDaVelhaNumeros
{
    static void Main()
    {
        string[,] matriz = new string[3, 3];
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                matriz[i, j] = " ";

        string jogadorAtual = "X";
        bool fimDeJogo = false;

        while (!fimDeJogo)
        {
            Console.Clear();
            Console.WriteLine("=== Jogo da Velha ===");
            ImprimirMatriz(matriz);

            // Jogada do jogador
            FazerJogada(matriz, jogadorAtual);

            // Verificar vitória
            if (VerificarHorizontal(matriz) || VerificarVertical(matriz) ||
                VerificarDiagonalPrincipal(matriz) || VerificarDiagonalSecundaria(matriz))
            {
                Console.Clear();
                ImprimirMatriz(matriz);
                Console.WriteLine($"Jogador {jogadorAtual} venceu!");
                fimDeJogo = true;
            }
            // Verificar empate
            else if (VerificarEmpate(matriz))
            {
                Console.Clear();
                ImprimirMatriz(matriz);
                Console.WriteLine("Empate!");
                fimDeJogo = true;
            }
            else
            {
                jogadorAtual = (jogadorAtual == "X") ? "O" : "X";
            }
        }

        Console.WriteLine("Fim de jogo!");
    }

    static void ImprimirMatriz(string[,] matriz)
    {
        int num = 1;
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                string valor = string.IsNullOrWhiteSpace(matriz[i, j]) ? num.ToString() : matriz[i, j];
                Console.Write($" {valor} ");
                if (j < 2) Console.Write("|");
                num++;
            }
            Console.WriteLine();
            if (i < 2) Console.WriteLine("---+---+---");
        }
        Console.WriteLine();
    }

    static void FazerJogada(string[,] matriz, string jogador)
    {
        while (true)
        {
            Console.WriteLine($"Jogador {jogador}, escolha uma posição (1-9):");
            string input = Console.ReadLine();

            if (!int.TryParse(input, out int pos) || pos < 1 || pos > 9)
            {
                Console.WriteLine("Entrada inválida! Digite um número de 1 a 9.");
                continue;
            }

            int linha = (pos - 1) / 3;
            int coluna = (pos - 1) % 3;

            if (!string.IsNullOrWhiteSpace(matriz[linha, coluna]))
            {
                Console.WriteLine("Posição ocupada! Escolha outra.");
                continue;
            }

            matriz[linha, coluna] = jogador;
            break;
        }
    }

    static bool VerificarHorizontal(string[,] matriz)
    {
        for (int i = 0; i < 3; i++)
        {
            if (!string.IsNullOrWhiteSpace(matriz[i, 0]) &&
                matriz[i, 0] == matriz[i, 1] &&
                matriz[i, 1] == matriz[i, 2])
                return true;
        }
        return false;
    }

    static bool VerificarVertical(string[,] matriz)
    {
        for (int j = 0; j < 3; j++)
        {
            if (!string.IsNullOrWhiteSpace(matriz[0, j]) &&
                matriz[0, j] == matriz[1, j] &&
                matriz[1, j] == matriz[2, j])
                return true;
        }
        return false;
    }

    static bool VerificarDiagonalPrincipal(string[,] matriz)
    {
        return !string.IsNullOrWhiteSpace(matriz[0, 0]) &&
               matriz[0, 0] == matriz[1, 1] &&
               matriz[1, 1] == matriz[2, 2];
    }

    static bool VerificarDiagonalSecundaria(string[,] matriz)
    {
        return !string.IsNullOrWhiteSpace(matriz[0, 2]) &&
               matriz[0, 2] == matriz[1, 1] &&
               matriz[1, 1] == matriz[2, 0];
    }

    static bool VerificarEmpate(string[,] matriz)
    {
        for (int i = 0; i < 3; i++)
            for (int j = 0; j < 3; j++)
                if (string.IsNullOrWhiteSpace(matriz[i, j]))
                    return false;
        return true;
    }
}
