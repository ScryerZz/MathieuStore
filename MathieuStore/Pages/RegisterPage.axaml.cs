using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;

namespace MathieuStore.Pages
{
    public partial class RegisterPage : UserControl
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void BtnRegister_Click(object? sender, RoutedEventArgs e)
        {
            tbError.IsVisible = false;

            if (string.IsNullOrWhiteSpace(tbFullName.Text) ||
                string.IsNullOrWhiteSpace(tbUsername.Text) ||
                string.IsNullOrWhiteSpace(tbPassword.Text))
            {
                tbError.Text = "Заполните все обязательные поля";
                tbError.IsVisible = true;
                return;
            }

            bool usernameExists = App.DbContext.Users
                .Any(u => u.Username == tbUsername.Text);

            if (usernameExists)
            {
                tbError.Text = "Пользователь с таким именем уже существует";
                tbError.IsVisible = true;
                return;
            }

            var userRole = App.DbContext.Roles
                .FirstOrDefault(r => r.Name == "User");

            if (userRole == null)
            {
                tbError.Text = "Ошибка: роль пользователя не найдена";
                tbError.IsVisible = true;
                return;
            }

            var newUser = new Data.User
            {
                FullName    = tbFullName.Text!,
                Username    = tbUsername.Text!,
                Password    = tbPassword.Text!,
                ContactInfo = tbContact.Text,
                Balance     = 0,
                RoleId      = userRole.Id
            };

            App.DbContext.Users.Add(newUser);
            App.DbContext.SaveChanges();

            var mw = (MainWindow)this.VisualRoot!;
            mw.MainContent.Content = new LoginPage();
        }

        private void BtnBack_Click(object? sender, RoutedEventArgs e)
        {
            var mw = (MainWindow)this.VisualRoot!;
            mw.MainContent.Content = new LoginPage();
        }
    }
}
