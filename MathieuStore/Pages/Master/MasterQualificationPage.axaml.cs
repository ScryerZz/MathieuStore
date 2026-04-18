using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;

namespace MathieuStore.Pages.Master
{
    public partial class MasterQualificationPage : UserControl
    {
        public MasterQualificationPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            var master = App.DbContext.Masters
                .FirstOrDefault(m => m.UserId == MainWindow.CurrentUser!.Id);

            if (master == null) return;

            var hasPending = App.DbContext.QualificationRequests
                .Any(r => r.MasterId == master.Id && r.Status == "Pending");

            if (hasPending)
            {
                btnApply.IsEnabled = false;
                tbStatus.Text = "Заявка на повышение квалификации уже подана и ожидает рассмотрения.";
                tbStatus.IsVisible = true;
            }
            else
            {
                btnApply.IsEnabled = true;
                tbStatus.IsVisible = false;
            }
        }

        private void BtnApply_Click(object? sender, RoutedEventArgs e)
        {
            var master = App.DbContext.Masters
                .FirstOrDefault(m => m.UserId == MainWindow.CurrentUser!.Id);

            if (master == null) return;

            App.DbContext.QualificationRequests.Add(new QualificationRequest
            {
                MasterId  = master.Id,
                Status    = "Pending",
                CreatedAt = DateTime.UtcNow
            });
            App.DbContext.SaveChanges();

            LoadData();
        }
    }
}
