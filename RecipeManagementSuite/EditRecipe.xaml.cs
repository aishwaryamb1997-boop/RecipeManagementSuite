using System.Collections.Generic;
using System.Windows;

namespace RecipeManagementSuite
{
    public partial class EditRecipe : Window
    {
        private Recipe _recipe;
        private JsonStorageService _storage;
        private List<Category> _categories;

        public EditRecipe(Recipe recipe)
        {
            InitializeComponent();

            _recipe = recipe;
            _storage = new JsonStorageService();

            LoadCategories();
            LoadRecipeData();
        }

        private void LoadCategories()
        {
            _categories = _storage.LoadCategories();
            cmbCategory.ItemsSource = _categories;
            cmbCategory.DisplayMemberPath = "Name";
        }

        private void LoadRecipeData()
        {
            txtRecipeName.Text = _recipe.Name;
            cmbCategory.SelectedItem = _categories.Find(c => c.Name == _recipe.Category);
            txtIngredients.Text = _recipe.Ingredients;
            txtInstructions.Text = _recipe.Instructions;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _recipe.Name = txtRecipeName.Text;
            _recipe.Category = (cmbCategory.SelectedItem as Category)?.Name ?? "";
            _recipe.Ingredients = txtIngredients.Text;
            _recipe.Instructions = txtInstructions.Text;

            var allRecipes = _storage.LoadRecipes();

            // Try to match by ID first
            var index = allRecipes.FindIndex(r => r.Id == _recipe.Id);

            if (index >= 0)
            {
                allRecipes[index] = _recipe;
            }

            _storage.SaveRecipes(allRecipes);

            MessageBox.Show("Recipe updated successfully!");
            this.Close();
        }



        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
