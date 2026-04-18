using Avalonia.Controls;
using Avalonia.Interactivity;

namespace MathieuStore.Pages.User
{
    public partial class BalancePage : UserControl
    {
        public BalancePage()
        {
            InitializeComponent();
            tbBalance.Text = $"Баланс: {MainWindow.CurrentUser?.Balance:F2} ₽";
        }

        private void BtnTopUp_Click(object? sender, RoutedEventArgs e)
        {
            if (!decimal.TryParse(tbAmount.Text, out var amount) || amount <= 0)
            {
                tbError.IsVisible = true;
                return;
            }
            tbError.IsVisible = false;

            var user = App.DbContext.Users.Find(MainWindow.CurrentUser!.Id)!;
            user.Balance += amount;
            App.DbContext.SaveChanges();
            MainWindow.CurrentUser!.Balance = user.Balance;
            tbBalance.Text = $"Баланс: {user.Balance:F2} ₽";
        }
    }
}
