using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace sayiTahminEtme
{
    class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            int[] targetNumber = new int[4];
            bool[] figuresUsed = new bool[10]; 

          
            for (int i = 0; i < 4; i++)
            {
                int newFigure;
                do
                {
                    newFigure = rnd.Next(0, 10);
                } while (figuresUsed[newFigure]); 

                targetNumber[i] = newFigure;
                figuresUsed[newFigure] = true;
            }

            int numberOfAttempts = 0;
            bool found = false;

            Console.WriteLine("4 haneli sayıyı tahmin etmeye çalışın!");

            while (!found)
            {
                Console.Write("Tahmininizi girin (4 basamaklı ve tekrar etmeyen rakamlar): ");
                string guess = Console.ReadLine();

               
                if (guess.Length != 4 || !justFigures(guess) || IsThereAnyRepeatingNumber(guess))
                {
                    Console.WriteLine("Hatalı giriş! Lütfen 4 farklı rakam içeren bir sayı girin.");
                    continue;
                }

                numberOfAttempts++;
                string result = "";

                
                for (int i = 0; i < 4; i++)
                {
                    int predictedFigure = guess[i] - '0';

                    if (predictedFigure == targetNumber[i])
                    {
                        result += "✔ ";
                    }
                    else if (Array.IndexOf(targetNumber, predictedFigure) != -1)
                    {
                        result += "0 ";
                    }
                    else
                    {
                        result+= "X ";
                    }
                }

                Console.WriteLine(result.Trim());

                
                if (!result.Contains("0") && !result.Contains("X"))
                {
                    found= true;
                    Console.WriteLine($"Tebrikler! {numberOfAttempts} denemede doğru tahmin ettiniz.");
                }
            }

            Console.WriteLine("Oyunu kapatmak için bir tuşa basın...");
            Console.ReadKey();
        }

      
        static bool justFigures(string input)
        {
            foreach (char c in input)
            {
                if (c < '0' || c > '9')
                    return false;
            }
            return true;
        }

      
        static bool IsThereAnyRepeatingNumber(string input)
        {
            bool[] used = new bool[10];

            foreach (char c in input)
            {
                int figure = c - '0';
                if (used[figure])
                    return true;
                used[figure] = true;
            }
            return false;
        }
    }
}
    
