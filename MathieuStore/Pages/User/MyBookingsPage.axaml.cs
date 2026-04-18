using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;
using Microsoft.EntityFrameworkCore;

namespace MathieuStore.Pages.User
{
    public partial class MyBookingsPage : UserControl
    {
        public MyBookingsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgBookings.ItemsSource = App.DbContext.Bookings
                .Include(b => b.Service)
                .Include(b => b.Master).ThenInclude(m => m!.User)
                .Where(b => b.UserId == MainWindow.CurrentUser!.Id)
                .ToList();
        }

        private void DgBookings_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            btnCancel.IsEnabled = dgBookings.SelectedItem is Booking b && b.Status == "Pending";
        }

        private void BtnCancel_Click(object? sender, RoutedEventArgs e)
        {
            var b = (Booking)dgBookings.SelectedItem!;
            b.Status = "Cancelled";
            App.DbContext.SaveChanges();
            LoadData();
        }
    }
}
