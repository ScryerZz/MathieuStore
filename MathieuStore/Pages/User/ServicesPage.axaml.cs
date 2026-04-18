using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using MathieuStore.Data;
using MathieuStore.Windows;
using Microsoft.EntityFrameworkCore;

namespace MathieuStore.Pages.User
{
    public partial class ServicesPage : UserControl
    {
        public ServicesPage()
        {
            InitializeComponent();
            LoadCollections();
            LoadData();
        }

        private void LoadCollections()
        {
            var collections = App.DbContext.Collections.ToList();
            cbCollection.ItemsSource = collections;
            cbCollection.DisplayMemberBinding = new Avalonia.Data.Binding("Name");
        }

        private void LoadData()
        {
            var query = App.DbContext.Services
                .Include(s => s.Collection)
                .Include(s => s.Master).ThenInclude(m => m!.User)
                .AsQueryable();

            if (cbCollection.SelectedItem is Collection col)
                query = query.Where(s => s.CollectionId == col.Id);

            dgServices.ItemsSource = query.ToList();
        }

        private void CbCollection_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            LoadData();
        }

        private void BtnResetFilter_Click(object? sender, RoutedEventArgs e)
        {
            cbCollection.SelectedItem = null;
            LoadData();
        }

        private void DgServices_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            btnBook.IsEnabled = dgServices.SelectedItem != null;
        }

        private async void BtnBook_Click(object? sender, RoutedEventArgs e)
        {
            var selected = (Service)dgServices.SelectedItem!;
            var win = new BookingWindow(selected);
            await win.ShowDialog((Window)this.GetVisualRoot()!);
            LoadData();
        }
    }
}
