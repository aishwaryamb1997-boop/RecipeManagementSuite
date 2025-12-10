using System.Windows;

namespace RecipeManagementSuite
{
    public partial class HelpAbout : Window
    {
        public HelpAbout()
        {
            InitializeComponent();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
