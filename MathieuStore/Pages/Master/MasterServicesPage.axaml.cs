using System.Linq;
using Avalonia.Controls;
using MathieuStore.Data;
using Microsoft.EntityFrameworkCore;

namespace MathieuStore.Pages.Master
{
    public partial class MasterServicesPage : UserControl
    {
        public MasterServicesPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var master = App.DbContext.Masters
                .FirstOrDefault(m => m.UserId == MainWindow.CurrentUser!.Id);

            if (master == null)
            {
                dgServices.ItemsSource = null;
                return;
            }

            dgServices.ItemsSource = App.DbContext.Services
                .Include(s => s.Collection)
                .Where(s => s.MasterId == master.Id)
                .ToList();
        }
    }
}
