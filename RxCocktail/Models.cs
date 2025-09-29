using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Serialization;

namespace RxCocktail
{
   
    public sealed class DrinksList
    {
        [JsonPropertyName("drinks")]
        public List<DrinkSummary>? Drinks { get; set; }
    }

    public sealed class DrinkSummary
    {
        [JsonPropertyName("idDrink")]
        public string IdDrink { get; set; } = "";

        [JsonPropertyName("strDrink")]
        public string Name { get; set; } = "";

        [JsonPropertyName("strDrinkThumb")]
        public string? Thumb { get; set; }
    }

    
    public sealed class DrinksDetailEnvelope
    {
        [JsonPropertyName("drinks")]
        public List<CocktailDetail>? Drinks { get; set; }
    }

    public sealed class CocktailDetail
    {
        [JsonPropertyName("idDrink")]
        public string IdDrink { get; set; } = "";

        [JsonPropertyName("strDrink")]
        public string Name { get; set; } = "";

      
        [JsonPropertyName("strIngredient1")] public string? Ingredient1 { get; set; }
        [JsonPropertyName("strIngredient2")] public string? Ingredient2 { get; set; }
        [JsonPropertyName("strIngredient3")] public string? Ingredient3 { get; set; }
        [JsonPropertyName("strIngredient4")] public string? Ingredient4 { get; set; }
        [JsonPropertyName("strIngredient5")] public string? Ingredient5 { get; set; }
        [JsonPropertyName("strIngredient6")] public string? Ingredient6 { get; set; }
        [JsonPropertyName("strIngredient7")] public string? Ingredient7 { get; set; }
        [JsonPropertyName("strIngredient8")] public string? Ingredient8 { get; set; }
        [JsonPropertyName("strIngredient9")] public string? Ingredient9 { get; set; }
        [JsonPropertyName("strIngredient10")] public string? Ingredient10 { get; set; }
        [JsonPropertyName("strIngredient11")] public string? Ingredient11 { get; set; }
        [JsonPropertyName("strIngredient12")] public string? Ingredient12 { get; set; }
        [JsonPropertyName("strIngredient13")] public string? Ingredient13 { get; set; }
        [JsonPropertyName("strIngredient14")] public string? Ingredient14 { get; set; }
        [JsonPropertyName("strIngredient15")] public string? Ingredient15 { get; set; }

        public IEnumerable<string> ExtractIngredients()
        {
            var props = new[]
            {
                Ingredient1, Ingredient2, Ingredient3, Ingredient4, Ingredient5,
                Ingredient6, Ingredient7, Ingredient8, Ingredient9, Ingredient10,
                Ingredient11, Ingredient12, Ingredient13, Ingredient14, Ingredient15
            };
            return props.Where(p => !string.IsNullOrWhiteSpace(p))!;
        }
    }
}
