using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace RecipeManagementSuite
{
    public partial class PrintPreview : Window
    {
        private List<Recipe> _recipes;

        public PrintPreview(List<Recipe> recipes)
        {
            InitializeComponent();
            _recipes = recipes;
            LoadPreview();
        }

        private void LoadPreview()
        {
            panelPreview.Children.Clear();

            foreach (var r in _recipes)
            {
                TextBlock txt = new TextBlock();
                txt.Text = $"Recipe: {r.Name}\nCategory: {r.Category}\n\nIngredients:\n{r.Ingredients}\n\nInstructions:\n{r.Instructions}";
                txt.Margin = new Thickness(0, 0, 0, 25);
                txt.FontSize = 14;
                panelPreview.Children.Add(txt);

                panelPreview.Children.Add(new Separator());
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        // Print option will be added later
        private void Print_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();

            if (printDialog.ShowDialog() == true)
            {
                StackPanel printablePanel = new StackPanel();

                foreach (var r in _recipes)
                {
                    TextBlock txt = new TextBlock();
                    txt.Text = $"Recipe: {r.Name}\nCategory: {r.Category}\n\nIngredients:\n{r.Ingredients}\n\nInstructions:\n{r.Instructions}";
                    txt.Margin = new Thickness(10);
                    txt.FontSize = 14;

                    printablePanel.Children.Add(txt);
                    printablePanel.Children.Add(new Separator());
                }

                printablePanel.Measure(new Size(printDialog.PrintableAreaWidth, printDialog.PrintableAreaHeight));
                printablePanel.Arrange(new Rect(new Point(0, 0), printablePanel.DesiredSize));

                printDialog.PrintVisual(printablePanel, "Recipes Print");
            }
        }

    }
}
