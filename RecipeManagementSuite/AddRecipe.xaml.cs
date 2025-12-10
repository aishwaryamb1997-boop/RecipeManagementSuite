using System.Collections.Generic;
using System.Windows;

namespace RecipeManagementSuite
{
    public partial class AddRecipe : Window
    {
        private JsonStorageService _storage;
        private List<Category> _categories;

        public AddRecipe()
        {
            InitializeComponent();
            _storage = new JsonStorageService();
            LoadCategories();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string name = txtRecipeName.Text;
            string category = cmbCategory.SelectedItem is Category cat ? cat.Name : "";

            string ingredients = txtIngredients.Text;
            string instructions = txtInstructions.Text;

            Recipe recipe = new Recipe
            {
                Name = name,
                Category = category,
                Ingredients = ingredients,
                Instructions = instructions
            };

            JsonStorageService storage = new JsonStorageService();
            var recipes = storage.LoadRecipes(); // Load existing
            recipes.Add(recipe);                 // Add new
            storage.SaveRecipes(recipes);        // Save all

            MessageBox.Show("Recipe saved successfully!");
            this.Close();
        }


        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void LoadCategories()
        {
            _categories = _storage.LoadCategories();
            cmbCategory.ItemsSource = _categories;
            cmbCategory.DisplayMemberPath = "Name";
        }

    }
}
