using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;

namespace MathieuStore.Windows
{
    public partial class EditCollectionWindow : Window
    {
        private readonly Collection _collection;

        public EditCollectionWindow()
        {
            InitializeComponent();
            _collection = null!;
        }

        public EditCollectionWindow(Collection collection)
        {
            InitializeComponent();
            _collection = collection;
            tbName.Text = collection.Name;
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
            _collection.Name = tbName.Text.Trim();
            App.DbContext.SaveChanges();
            Close();
        }

        private void BtnCancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
