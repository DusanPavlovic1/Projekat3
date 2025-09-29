using System;
using System.Collections.Generic;
using System.Linq;

namespace RxCocktail
{
    public static class WordCloudRenderer
    {
        public static void PrintTable(List<(string Ingredient, int Count)> list, int topN = 30)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("=== Najčešći sastojci (Top {0}) ===", topN);
            Console.ResetColor();

            Console.WriteLine("{0,-25} {1,6}", "Sastojak", "Broj");

            foreach (var item in list.Take(topN))
            {
                Console.WriteLine("{0,-25} {1,6}", item.Ingredient, item.Count);
            }
        }

        public static void PrintBars(List<(string Ingredient, int Count)> list, int topN = 20)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("=== Word Cloud (ASCII bar chart, Top {0}) ===", topN);
            Console.ResetColor();

            int max = list.FirstOrDefault().Count;
            int width = 50;

            foreach (var (ingredient, count) in list.Take(topN))
            {
                int barLen = (int)Math.Round((double)count / max * width);
                string bar = new string('#', barLen);
                Console.WriteLine("{0,-20} | {1} ({2})", ingredient, bar, count);
            }
        }
    }
}
