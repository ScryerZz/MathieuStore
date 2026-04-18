using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;
using Microsoft.EntityFrameworkCore;

namespace MathieuStore.Windows
{
    public partial class AssignMasterWindow : Window
    {
        private readonly Service _service;
        private List<Master> _masters = new();

        public AssignMasterWindow()
        {
            InitializeComponent();
            _service = null!;
        }

        public AssignMasterWindow(Service service)
        {
            InitializeComponent();
            _service = service;

            _masters = App.DbContext.Masters
                .Include(m => m.User)
                .ToList();

            cbMaster.ItemsSource = _masters;
            cbMaster.DisplayMemberBinding = new Avalonia.Data.Binding("User.FullName");

            if (service.MasterId.HasValue)
                cbMaster.SelectedItem = _masters.FirstOrDefault(m => m.Id == service.MasterId.Value);
        }

        private void BtnAssign_Click(object? sender, RoutedEventArgs e)
        {
            if (cbMaster.SelectedItem is not Master master)
            {
                tbError.Text = "Выберите мастера";
                tbError.IsVisible = true;
                return;
            }

            _service.MasterId = master.Id;
            App.DbContext.SaveChanges();
            Close();
        }

        private void BtnCancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
