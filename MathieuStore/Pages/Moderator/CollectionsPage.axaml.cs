using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using MathieuStore.Data;
using MathieuStore.Windows;

namespace MathieuStore.Pages.Moderator
{
    public partial class CollectionsPage : UserControl
    {
        public CollectionsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgCollections.ItemsSource = App.DbContext.Collections.ToList();
        }

        private async void BtnAdd_Click(object? sender, RoutedEventArgs e)
        {
            var win = new AddCollectionWindow();
            await win.ShowDialog((Window)this.GetVisualRoot()!);
            LoadData();
        }

        private async void BtnEdit_Click(object? sender, RoutedEventArgs e)
        {
            if (dgCollections.SelectedItem is not Collection selected) return;
            var win = new EditCollectionWindow(selected);
            await win.ShowDialog((Window)this.GetVisualRoot()!);
            LoadData();
        }
    }
}
