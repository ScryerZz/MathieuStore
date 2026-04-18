using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using MathieuStore.Data;
using MathieuStore.Windows;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace MathieuStore.Pages.Admin
{
    public partial class UsersPage : UserControl
    {
        public UsersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgUsers.ItemsSource = App.DbContext.Users
                .Include(u => u.Role)
                .ToList();
        }

        private async void BtnEdit_Click(object? sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is not Data.User selected) return;
            var win = new EditUserWindow(selected);
            await win.ShowDialog((Window)this.GetVisualRoot()!);
            LoadData();
        }

        private async void BtnDelete_Click(object? sender, RoutedEventArgs e)
        {
            if (dgUsers.SelectedItem is not Data.User selected) return;
            var result = await MessageBoxManager.GetMessageBoxStandard(
                "Удаление", "Удалить пользователя?", ButtonEnum.YesNo).ShowAsync();
            if (result == ButtonResult.Yes)
            {
                App.DbContext.Users.Remove(selected);
                App.DbContext.SaveChanges();
                LoadData();
            }
        }
    }
}
