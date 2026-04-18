using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;
using Microsoft.EntityFrameworkCore;

namespace MathieuStore.Pages.Moderator
{
    public partial class MastersPage : UserControl
    {
        public MastersPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgMasters.ItemsSource = App.DbContext.Masters
                .Include(m => m.User)
                .Include(m => m.Services)
                .ToList();
        }

        private void BtnPromote_Click(object? sender, RoutedEventArgs e)
        {
            if (dgMasters.SelectedItem is not Data.Master master) return;
            master.QualificationLevel++;
            App.DbContext.SaveChanges();
            LoadData();
        }
    }
}
