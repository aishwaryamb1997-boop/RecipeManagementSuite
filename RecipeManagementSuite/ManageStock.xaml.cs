using System.Collections.Generic;
using System.Windows;

namespace RecipeManagementSuite
{
    public partial class ManageStock : Window
    {
        private JsonStorageService _storage;
        private List<Ingredient> _ingredients;

        public ManageStock()
        {
            InitializeComponent();
            _storage = new JsonStorageService();
            LoadIngredients();
        }

        private void LoadIngredients()
        {
            _ingredients = _storage.LoadIngredients();
            dataGridIngredients.ItemsSource = null;
            dataGridIngredients.ItemsSource = _ingredients;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string ingName = txtIngredientName.Text.Trim();
            if (!int.TryParse(txtQuantity.Text, out int qty))
            {
                MessageBox.Show("Quantity must be a number.");
                return;
            }

            if (string.IsNullOrWhiteSpace(ingName))
            {
                MessageBox.Show("Enter ingredient name.");
                return;
            }

            _ingredients.Add(new Ingredient { Name = ingName, Quantity = qty });
            _storage.SaveIngredients(_ingredients);
            LoadIngredients();

            txtIngredientName.Clear();
            txtQuantity.Clear();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
