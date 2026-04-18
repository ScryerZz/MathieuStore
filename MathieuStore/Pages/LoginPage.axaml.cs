using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Microsoft.EntityFrameworkCore;

namespace MathieuStore.Pages
{
    public partial class LoginPage : UserControl
    {
        public LoginPage()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object? sender, RoutedEventArgs e)
        {
            tbError.IsVisible = false;

            var user = App.DbContext.Users
                .Include(u => u.Role)
                .FirstOrDefault(u => u.Username == tbUsername.Text && u.Password == tbPassword.Text);

            if (user == null)
            {
                tbError.IsVisible = true;
                return;
            }

            MainWindow.CurrentUser = user;
            var mw = (MainWindow)this.VisualRoot!;
            mw.NavigateAfterLogin(user);
        }

        private void BtnRegister_Click(object? sender, RoutedEventArgs e)
        {
            var mw = (MainWindow)this.VisualRoot!;
            mw.MainContent.Content = new RegisterPage();
        }
    }
}
