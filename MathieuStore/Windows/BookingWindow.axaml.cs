using System;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;
using MsBox.Avalonia;

namespace MathieuStore.Windows
{
    public partial class BookingWindow : Window
    {
        private readonly Service _service = null!;

        public BookingWindow()
        {
            InitializeComponent();
        }

        public BookingWindow(Service service)
        {
            InitializeComponent();
            _service = service;
            tbServiceName.Text = service.Name;
            tbMasterName.Text = service.Master?.User?.FullName ?? "Мастер не назначен";
        }

        private async void BtnConfirm_Click(object? sender, RoutedEventArgs e)
        {
            if (dpDate.SelectedDate == null ||
                DateOnly.FromDateTime(dpDate.SelectedDate.Value.DateTime) <= DateOnly.FromDateTime(DateTime.Today))
            {
                tbError.IsVisible = true;
                return;
            }
            tbError.IsVisible = false;

            var bookingDate = DateOnly.FromDateTime(dpDate.SelectedDate.Value.DateTime);
            int queueNum = App.DbContext.Bookings
                .Count(b => b.MasterId == _service.MasterId && b.BookingDate == bookingDate) + 1;

            App.DbContext.Bookings.Add(new Booking
            {
                UserId      = MainWindow.CurrentUser!.Id,
                ServiceId   = _service.Id,
                MasterId    = _service.MasterId!.Value,
                BookingDate = bookingDate,
                QueueNumber = queueNum,
                Status      = "Pending"
            });
            App.DbContext.SaveChanges();

            await MessageBoxManager.GetMessageBoxStandard("Запись", $"Ваш номер в очереди: {queueNum}").ShowAsync();
            Close();
        }

        private void BtnCancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
