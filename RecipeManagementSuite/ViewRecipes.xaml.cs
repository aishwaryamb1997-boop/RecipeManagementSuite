using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace RecipeManagementSuite
{
    public partial class ViewRecipes : Window
    {
        private JsonStorageService _storage;
        private List<Recipe> _allRecipes;
        private List<Category> _categories;

        private void DeleteRecipe_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is Recipe recipe)
            {
                var result = MessageBox.Show(
                    $"Are you sure you want to delete '{recipe.Name}'?",
                    "Confirm Delete",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    _allRecipes.Remove(recipe);
                    _storage.SaveRecipes(_allRecipes);
                    ApplyFilters(); // refresh table with current search/filter
                }
            }
        }


        public ViewRecipes()
        {
            InitializeComponent();
            _storage = new JsonStorageService();
            LoadData();
        }

        private void LoadData()
        {
            _allRecipes = _storage.LoadRecipes();
            _categories = _storage.LoadCategories();

            dataGridRecipes.ItemsSource = _allRecipes;

            var list = _categories.Select(c => c.Name).ToList();
            list.Insert(0, "All");

            cmbFilterCategory.ItemsSource = list;
            cmbFilterCategory.SelectedIndex = 0;
        }


        private void Search_Changed(object sender, System.Windows.Controls.TextChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Filter_Changed(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            ApplyFilters();
        }

        private void Refresh_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            cmbFilterCategory.SelectedIndex = 0;
            LoadData();
        }

        private void ApplyFilters()
        {
            IEnumerable<Recipe> filtered = _allRecipes;

            // search filter
            if (!string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                string search = txtSearch.Text.ToLower();
                filtered = filtered.Where(r =>
                    r.Name.ToLower().Contains(search) ||
                    r.Category.ToLower().Contains(search) ||
                    r.Ingredients.ToLower().Contains(search));
            }

            // category filter
            if (cmbFilterCategory.SelectedIndex > 0)
            {
                string category = cmbFilterCategory.SelectedItem.ToString();
                filtered = filtered.Where(r => r.Category == category);
            }

            dataGridRecipes.ItemsSource = filtered.ToList();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
        private void PrintPreview_Click(object sender, RoutedEventArgs e)
        {
            List<Recipe> recipesToPrint = dataGridRecipes.ItemsSource as List<Recipe>;

            if (recipesToPrint == null || recipesToPrint.Count == 0)
            {
                MessageBox.Show("Nothing to preview.");
                return;
            }

            PrintPreview preview = new PrintPreview(recipesToPrint);
            preview.ShowDialog();
        }
        private void EditRecipe_Click(object sender, RoutedEventArgs e)
        {
            if ((sender as FrameworkElement)?.DataContext is Recipe recipe)
            {
                EditRecipe edit = new EditRecipe(recipe);
                edit.ShowDialog();

                // Reload list after editing
                LoadData();
                ApplyFilters();
            }
        }



    }
}
