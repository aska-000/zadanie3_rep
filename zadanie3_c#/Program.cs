using System;

namespace zadanie3
{
    public class Logic
    {
        public static string[] SortWords(string[] words)
        {
            for (int i = 0; i < words.Length; i++)
            {
                for (int j = i + 1; j < words.Length; j++)
                {
                    if (words[i].Length < words[j].Length)
                    {
                        string temp = words[i];
                        words[i] = words[j];
                        words[j] = temp;
                    }
                }
            }
            return words; 
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Введите предложение: ");
            string sentence = Console.ReadLine();

            string[] words = sentence.Split(' ');

            words = Logic.SortWords(words);

            Console.WriteLine("Результат: ");

            for (int i = 0; i < words.Length; i++)
            {
                Console.WriteLine(words[i] + " ");
            }

            /*foreach (string word in words)
             * {
             *      Console.WriteLine(word + " ");
             * }*/
        }
    }
}
