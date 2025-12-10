using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace RecipeManagementSuite
{
    /// <summary>
    /// Interaction logic for Dashboard.xaml
    /// </summary>
    public partial class Dashboard : Window
    {
        public Dashboard()
        {
            InitializeComponent();
        }
        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            // After logout return back to Login screen
            LoginWindow login = new LoginWindow();
            login.Show();

            // Close current dashboard
            this.Close();
        }
        private void AddRecipe_Click(object sender, RoutedEventArgs e)
        {
            AddRecipe addRecipe = new AddRecipe();
            addRecipe.ShowDialog();
        }
        private void ViewRecipes_Click(object sender, RoutedEventArgs e)
        {
            ViewRecipes view = new ViewRecipes();
            view.ShowDialog();
        }
        private void ManageCategory_Click(object sender, RoutedEventArgs e)
        {
            ManageCategory manageCategory = new ManageCategory();
            manageCategory.ShowDialog();
        }

        private void ManageStock_Click(object sender, RoutedEventArgs e)
        {
            ManageStock stock = new ManageStock();
            stock.ShowDialog();
        }
        private void HelpAbout_Click(object sender, RoutedEventArgs e)
        {
            HelpAbout help = new HelpAbout();
            help.ShowDialog();
        }

        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            Settings settings = new Settings();
            settings.ShowDialog();
        }
        private void PrintPreview_Click(object sender, RoutedEventArgs e)
        {
            // Load recipes and open preview
            JsonStorageService storage = new JsonStorageService();
            var recipes = storage.LoadRecipes();

            if (recipes.Count == 0)
            {
                MessageBox.Show("No recipes available to preview.");
                return;
            }

            PrintPreview preview = new PrintPreview(recipes);
            preview.ShowDialog();
        }


    }
}
