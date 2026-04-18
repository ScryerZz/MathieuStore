using System.Linq;
using Avalonia.Controls;
using MathieuStore.Data;
using Microsoft.EntityFrameworkCore;

namespace MathieuStore.Pages.Master
{
    public partial class MasterClientsPage : UserControl
    {
        public MasterClientsPage()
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
                dgClients.ItemsSource = null;
                return;
            }

            dgClients.ItemsSource = App.DbContext.Bookings
                .Include(b => b.User)
                .Include(b => b.Service)
                .Where(b => b.MasterId == master.Id)
                .ToList();
        }
    }
}
