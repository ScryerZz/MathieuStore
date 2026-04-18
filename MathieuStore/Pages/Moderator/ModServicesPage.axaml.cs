using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using MathieuStore.Data;
using MathieuStore.Windows;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace MathieuStore.Pages.Moderator
{
    public partial class ModServicesPage : UserControl
    {
        public ModServicesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgServices.ItemsSource = App.DbContext.Services
                .Include(s => s.Collection)
                .Include(s => s.Master).ThenInclude(m => m!.User)
                .ToList();
        }

        private async void BtnAdd_Click(object? sender, RoutedEventArgs e)
        {
            var win = new AddServiceWindow();
            await win.ShowDialog((Window)this.GetVisualRoot()!);
            LoadData();
        }

        private async void BtnEdit_Click(object? sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem is not Service selected) return;
            var win = new EditServiceWindow(selected);
            await win.ShowDialog((Window)this.GetVisualRoot()!);
            LoadData();
        }

        private async void BtnDelete_Click(object? sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem is not Service selected) return;
            var result = await MessageBoxManager.GetMessageBoxStandard(
                "Удаление", "Удалить услугу?", ButtonEnum.YesNo).ShowAsync();
            if (result == ButtonResult.Yes)
            {
                App.DbContext.Services.Remove(selected);
                App.DbContext.SaveChanges();
                LoadData();
            }
        }

        private async void BtnAssignMaster_Click(object? sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem is not Service selected) return;
            var win = new AssignMasterWindow(selected);
            await win.ShowDialog((Window)this.GetVisualRoot()!);
            LoadData();
        }

        private void BtnUnassignMaster_Click(object? sender, RoutedEventArgs e)
        {
            if (dgServices.SelectedItem is not Service selected) return;
            selected.MasterId = null;
            App.DbContext.SaveChanges();
            LoadData();
        }
    }
}
