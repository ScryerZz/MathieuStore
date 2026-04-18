using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;

namespace MathieuStore.Windows
{
    public partial class AddCollectionWindow : Window
    {
        public AddCollectionWindow()
        {
            InitializeComponent();
        }

        private void BtnSave_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                tbError.Text = "Введите название коллекции";
                tbError.IsVisible = true;
                return;
            }

            tbError.IsVisible = false;
            App.DbContext.Collections.Add(new Collection { Name = tbName.Text.Trim() });
            App.DbContext.SaveChanges();
            Close();
        }

        private void BtnCancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
