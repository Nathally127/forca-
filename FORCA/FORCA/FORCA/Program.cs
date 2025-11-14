using System;
using System.Collections.Generic;
class forca
{
    const int T = 6; // Tentativas máximas
    static void Main()
    {
        string[] palavras = { "tablet", "palavra", "musica", "galeria", "notas",
                              "pinterest", "spotify", "calculadora", "celular" };
        bool jogar = true;
        while (jogar)
        {
            Random r = new Random();
            string secreta = palavras[r.Next(palavras.Length)];
            char[] exibe = new char[secreta.Length];
            for (int i = 0; i < exibe.Length; i++) exibe[i] = '_';
            List<char> usadas = new List<char>();
            int erros = 0;
            while (erros < T && Array.Exists(exibe, c => c == '_'))
            {
                Console.Clear();
                Forca(erros);
                Console.Write("\nPalavra: ");
                foreach (char c in exibe) Console.Write(c + " ");
                Console.WriteLine($"\nVocê ainda tem {T - erros} chances");
                Console.WriteLine("Letras já chutadas: " + string.Join(", ", usadas));
                char letra = LerLetra();
                if (usadas.Contains(letra)) continue;
                usadas.Add(letra);
                bool acerto = false;
                for (int i = 0; i < secreta.Length; i++)
                    if (secreta[i] == letra) { exibe[i] = letra; acerto = true; }
                if (!acerto)
                {
                    erros++;
                    Console.WriteLine("\nEita, essa não tem não!");
                    System.Threading.Thread.Sleep(1000); // pausa pra o jogador ver a mensagem
                }
                else
                {
                    Console.WriteLine("\nBoa! Essa letra tá na palavra!");
                    System.Threading.Thread.Sleep(800);
                }
            }
            Console.Clear();
            Forca(T);
            if (!Array.Exists(exibe, c => c == '_'))
                Console.WriteLine("\nMandou bem! A palavra era: " + secreta);
            else
                Console.WriteLine("\nFoi mal, perdeu! A palavra era: " + secreta);
            Console.Write("\nQuer jogar de novo? (S/N): ");
            string resposta = Console.ReadLine().ToUpper();
            if (resposta == "S")
            {
                jogar = true;
            }
            else
            {
                jogar = false;
                Console.WriteLine("\nValeu por jogar! Até a próxima! 🎮");
            }
        }
    }
    static char LerLetra()
    {
        while (true)
        {
            Console.Write("\nChute uma letra: ");
            string t = Console.ReadLine().ToLower();
            if (!string.IsNullOrWhiteSpace(t) && t.Length == 1 && char.IsLetter(t[0]))
                return t[0];
            Console.WriteLine("Não rolou, digita só uma letra!");
        }
    }
    static void Forca(int e)
    {
        Console.WriteLine(" ------");
        Console.WriteLine(" |  ");
        switch (e)
        {
            case 0: Console.WriteLine(); Console.WriteLine(); Console.WriteLine(); break;
            case 1: Console.WriteLine(" O"); Console.WriteLine(); Console.WriteLine(); break;
            case 2: Console.WriteLine(" O"); Console.WriteLine(" |"); Console.WriteLine(); break;
            case 3: Console.WriteLine(" O"); Console.WriteLine(" |\\"); Console.WriteLine(); break;
            case 4: Console.WriteLine(" O"); Console.WriteLine("/|\\"); Console.WriteLine(); break;
            case 5: Console.WriteLine(" O"); Console.WriteLine("/|\\"); Console.WriteLine(" /"); break;
            default: Console.WriteLine(" O"); Console.WriteLine("/|\\"); Console.WriteLine("/ \\"); break;
        }
    }
    
}
