using System;
using System.Collections.Generic;
using System.Linq;
using System.Reactive.Concurrency;
using System.Reactive.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace RxCocktail
{
    class Program
    {
      
        private const int MaxConcurrency = 12;

        static async Task<int> Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("[INFO] Startujem Rx pipeline…");

            var service = new CocktailService();

          
            var drinksObs = service.GetNonAlcoholicDrinks()
                .Do(_ => Console.WriteLine("[LOG] Lista koktela preuzeta (filter=a=Non_Alcoholic)."))
                .SelectMany(list => list?.Drinks?.ToObservable() ?? Observable.Empty<DrinkSummary>())
                .Publish() 
                .RefCount();

          
            var detailsObs =
                drinksObs
                    .Select(drink => drink.IdDrink)
                    .Where(id => !string.IsNullOrWhiteSpace(id))
                    .ObserveOn(ThreadPoolScheduler.Instance)
                    .Select(id => service.GetCocktailDetail(id)
                        .Do(_ => Console.WriteLine($"[LOG] Detalji dobijeni za koktel #{id}."))
                      
                        .Retry(2)
                        .Catch<CocktailDetail, Exception>(ex =>
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine($"[WARN] Preskačem koktel #{id}: {ex.Message}");
                            Console.ResetColor();
                            return Observable.Empty<CocktailDetail>();
                        })
                    )
                    .Merge(MaxConcurrency) 
                    .Publish()
                    .RefCount();

           
            var ingredientsObs =
                detailsObs
                    .SelectMany(detail => detail.ExtractIngredients())
                    .Select(IngredientNormalize)
                    .Where(s => !string.IsNullOrWhiteSpace(s))
                    .Do(ing => Console.WriteLine($"[TRACE] +ing: {ing}"))
                    .Publish()
                    .RefCount();

            var countsObs =
                ingredientsObs
                    .GroupBy(ing => ing)
                    .SelectMany(g => g.Count().Select(c => (Ingredient: g.Key, Count: c)))
                    .ToList();

        
            var counts = await countsObs;

            var top = counts
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.Ingredient)
                .ToList();

            Console.WriteLine();
            WordCloudRenderer.PrintTable(top, topN: 50);
            Console.WriteLine();
            WordCloudRenderer.PrintBars(top, topN: 30);

            Console.WriteLine("\n[INFO] Gotovo.");
            return 0;
        }

        
        static string IngredientNormalize(string raw)
        {
            var s = raw?.Trim().ToLowerInvariant() ?? "";
            s = System.Text.RegularExpressions.Regex.Replace(s, @"\s+", " ");

           
            var blacklist = new HashSet<string>
            {
                "-", "—", "–", "n/a", "na", "none"
            };
            return blacklist.Contains(s) ? "" : s;
        }
    }
}
