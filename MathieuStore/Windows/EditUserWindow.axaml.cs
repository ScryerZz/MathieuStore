using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;

namespace MathieuStore.Windows
{
    public partial class EditUserWindow : Window
    {
        private readonly User _user;

        public EditUserWindow()
        {
            InitializeComponent();
            _user = null!;
        }

        public EditUserWindow(User user)
        {
            InitializeComponent();
            _user = user;

            tbFullName.Text    = user.FullName;
            tbUsername.Text    = user.Username;
            tbPassword.Text    = user.Password;
            tbContactInfo.Text = user.ContactInfo;
        }

        private void BtnSave_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbFullName.Text))
            {
                tbError.Text = "Введите имя пользователя";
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

            tbError.IsVisible = false;

            _user.FullName    = tbFullName.Text.Trim();
            _user.Username    = tbUsername.Text.Trim();
            _user.Password    = tbPassword.Text.Trim();
            _user.ContactInfo = tbContactInfo.Text?.Trim();

            App.DbContext.SaveChanges();
            Close();
        }

        private void BtnCancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
