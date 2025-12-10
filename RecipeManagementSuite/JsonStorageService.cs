using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace RecipeManagementSuite
{
    public class JsonStorageService
    {
        private readonly string recipeFile = "recipes.json";

        public List<Recipe> LoadRecipes()
        {
            if (!File.Exists(recipeFile))
                return new List<Recipe>();

            string json = File.ReadAllText(recipeFile);
            return JsonConvert.DeserializeObject<List<Recipe>>(json) ?? new List<Recipe>();
        }

        public void SaveRecipes(List<Recipe> recipes)
        {
            string json = JsonConvert.SerializeObject(recipes, Formatting.Indented);
            File.WriteAllText(recipeFile, json);
        }
        private readonly string categoryFile = "categories.json";

        public List<Category> LoadCategories()
        {
            if (!File.Exists(categoryFile))
                return new List<Category>();

            string json = File.ReadAllText(categoryFile);
            return JsonConvert.DeserializeObject<List<Category>>(json) ?? new List<Category>();
        }

        public void SaveCategories(List<Category> categories)
        {
            string json = JsonConvert.SerializeObject(categories, Formatting.Indented);
            File.WriteAllText(categoryFile, json);
        }
        private readonly string ingredientFile = "ingredients.json";

        public List<Ingredient> LoadIngredients()
        {
            if (!File.Exists(ingredientFile))
                return new List<Ingredient>();

            string json = File.ReadAllText(ingredientFile);
            return JsonConvert.DeserializeObject<List<Ingredient>>(json) ?? new List<Ingredient>();
        }

        public void SaveIngredients(List<Ingredient> ingredients)
        {
            string json = JsonConvert.SerializeObject(ingredients, Formatting.Indented);
            File.WriteAllText(ingredientFile, json);
        }


    }
}
