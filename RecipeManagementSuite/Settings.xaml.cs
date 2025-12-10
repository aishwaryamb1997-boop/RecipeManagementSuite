using Microsoft.Win32;
using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;

namespace RecipeManagementSuite
{
    public partial class Settings : Window
    {
        private string[] files = { "recipes.json", "categories.json", "ingredients.json" };

        public Settings()
        {
            InitializeComponent();
        }

        private void ApplyTheme_Click(object sender, RoutedEventArgs e)
        {
            string theme = ((cmbTheme.SelectedItem as ComboBoxItem)?.Content)?.ToString();
            ResourceDictionary resource = new ResourceDictionary();

            if (theme == "Dark")
                resource.Source = new Uri("Themes/DarkTheme.xaml", UriKind.Relative);
            else
                resource.Source = new Uri("Themes/LightTheme.xaml", UriKind.Relative);

            Application.Current.Resources.MergedDictionaries.Clear();
            Application.Current.Resources.MergedDictionaries.Add(resource);

            MessageBox.Show($"{theme} Theme Applied");
        }


        private void Backup_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new SaveFileDialog();
            dialog.Title = "Select backup folder name";
            dialog.Filter = "Backup Folder (.backup)|*.backup";
            dialog.FileName = "RecipeBackup";

            if (dialog.ShowDialog() == true)
            {
                string folder = Path.GetDirectoryName(dialog.FileName) + "\\" + Path.GetFileNameWithoutExtension(dialog.FileName);
                Directory.CreateDirectory(folder);

                foreach (var file in files)
                {
                    if (File.Exists(file))
                        File.Copy(file, Path.Combine(folder, file), true);
                }

                MessageBox.Show("Backup Completed Successfully");
            }
        }

        private void Restore_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new OpenFileDialog();
            dialog.Title = "Select backup folder file";
            dialog.Filter = "Backup Folder (.backup)|*.backup";

            if (dialog.ShowDialog() == true)
            {
                string folder = Path.GetDirectoryName(dialog.FileName) + "\\" + Path.GetFileNameWithoutExtension(dialog.FileName);

                foreach (var file in files)
                {
                    string backupFile = Path.Combine(folder, file);

                    if (File.Exists(backupFile))
                        File.Copy(backupFile, file, true);
                }

                MessageBox.Show("Restore Completed. Restart App to Apply Changes.");
            }
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}
