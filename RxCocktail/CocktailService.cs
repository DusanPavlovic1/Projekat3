using System;
using System.Collections.Concurrent;
using System.Net.Http;
using System.Reactive.Linq;
using System.Text.Json;
using System.Threading.Tasks;

namespace RxCocktail
{
    public sealed class CocktailService : IDisposable
    {
        private readonly HttpClient _http = new HttpClient
        {
            BaseAddress = new Uri("https://www.thecocktaildb.com/api/json/v1/1/")
        };

        private readonly ConcurrentDictionary<string, string> _cache = new();

        private static readonly JsonSerializerOptions _json = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        };

        public IObservable<DrinksList?> GetNonAlcoholicDrinks()
        {
           
            const string path = "filter.php?a=Non_Alcoholic";
            return GetJson<DrinksList>(path);
        }

        public IObservable<CocktailDetail> GetCocktailDetail(string idDrink)
        {
           
            var path = $"lookup.php?i={Uri.EscapeDataString(idDrink)}";
            return GetJson<DrinksDetailEnvelope>(path)
                .Select(env =>
                {
                    if (env?.Drinks is { Count: > 0 })
                        return env.Drinks[0];
                    throw new InvalidOperationException("Prazni detalji (drinks) za id=" + idDrink);
                });
        }

        private IObservable<T?> GetJson<T>(string relativePath)
        {
            return Observable.FromAsync(async () =>
            {
             
                if (_cache.TryGetValue(relativePath, out var cached))
                {
                    Console.WriteLine($"[CACHE HIT] {relativePath}");
                    return JsonSerializer.Deserialize<T>(cached, _json);
                }

                Console.WriteLine($"[HTTP GET] {relativePath}");
                var resp = await _http.GetAsync(relativePath).ConfigureAwait(false);
                resp.EnsureSuccessStatusCode();
                var json = await resp.Content.ReadAsStringAsync().ConfigureAwait(false);

                _cache[relativePath] = json;
                return JsonSerializer.Deserialize<T>(json, _json);
            });
        }

        public void Dispose() => _http.Dispose();
    }
}
