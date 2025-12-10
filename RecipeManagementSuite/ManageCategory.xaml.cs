using System.Collections.Generic;
using System.Windows;

namespace RecipeManagementSuite
{
    public partial class ManageCategory : Window
    {
        private JsonStorageService _storage;
        private List<Category> _categories;

        public ManageCategory()
        {
            InitializeComponent();
            _storage = new JsonStorageService();
            LoadCategories();
        }

        private void LoadCategories()
        {
            _categories = _storage.LoadCategories();
            dataGridCategories.ItemsSource = null;
            dataGridCategories.ItemsSource = _categories;
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            string name = txtCategoryName.Text.Trim();
            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Please enter category name.");
                return;
            }

            _categories.Add(new Category { Name = name });
            _storage.SaveCategories(_categories);
            LoadCategories();
            txtCategoryName.Clear();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
