using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using MathieuStore.Windows;
using Microsoft.EntityFrameworkCore;

namespace MathieuStore.Pages.Admin
{
    public partial class EmployeesPage : UserControl
    {
        public EmployeesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgEmployees.ItemsSource = App.DbContext.Users
                .Include(u => u.Role)
                .Where(u => u.Role!.Name == "Master" || u.Role!.Name == "Moderator")
                .ToList();
        }

        private async void BtnAddEmployee_Click(object? sender, RoutedEventArgs e)
        {
            var win = new AddEmployeeWindow();
            await win.ShowDialog((Window)this.GetVisualRoot()!);
            LoadData();
        }
    }
}
