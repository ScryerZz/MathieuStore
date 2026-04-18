using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;

namespace MathieuStore.Windows
{
    public partial class AddEmployeeWindow : Window
    {
        public AddEmployeeWindow()
        {
            InitializeComponent();
            cbRole.ItemsSource = new List<string> { "Master", "Moderator" };
            cbRole.SelectedIndex = 0;
        }

        private void BtnSave_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFullName.Text))
            {
                tbError.Text = "Введите полное имя";
                tbError.IsVisible = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(tbUsername.Text))
            {
                tbError.Text = "Введите логин";
                tbError.IsVisible = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(tbPassword.Text))
            {
                tbError.Text = "Введите пароль";
                tbError.IsVisible = true;
                return;
            }

            if (cbRole.SelectedItem is not string roleName)
            {
                tbError.Text = "Выберите роль";
                tbError.IsVisible = true;
                return;
            }

            var existingUser = App.DbContext.Users
                .FirstOrDefault(u => u.Username == tbUsername.Text.Trim());
            if (existingUser != null)
            {
                tbError.Text = "Пользователь с таким логином уже существует";
                tbError.IsVisible = true;
                return;
            }

            tbError.IsVisible = false;

            var role = App.DbContext.Roles.First(r => r.Name == roleName);

            var newUser = new User
            {
                FullName    = tbFullName.Text.Trim(),
                Username    = tbUsername.Text.Trim(),
                Password    = tbPassword.Text.Trim(),
                ContactInfo = null,
                Balance     = 0,
                RoleId      = role.Id
            };

            App.DbContext.Users.Add(newUser);
            App.DbContext.SaveChanges();

            if (roleName == "Master")
            {
                App.DbContext.Masters.Add(new Master
                {
                    UserId             = newUser.Id,
                    QualificationLevel = 1
                });
                App.DbContext.SaveChanges();
            }

            Close();
        }

        private void BtnCancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
