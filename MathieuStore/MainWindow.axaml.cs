using Avalonia.Controls;
using MathieuStore.Data;
using MathieuStore.Pages;
using MathieuStore.Pages.User;
using MathieuStore.Pages.Moderator;
using MathieuStore.Pages.Admin;
using MathieuStore.Pages.Master;
using MsBox.Avalonia;
using MsBox.Avalonia.Enums;

namespace MathieuStore
{
    public partial class MainWindow : Window
    {
        public static User? CurrentUser { get; set; }

        public MainWindow()
        {
            InitializeComponent();
            MainContent.Content = new LoginPage();
        }

        public void NavigateAfterLogin(User user)
        {
            HideAllNavButtons();

            MainContent.Content = user.Role?.Name switch
            {
                "User"          => ShowUserNav(),
                "Moderator"     => ShowModeratorNav(),
                "Administrator" => ShowAdminNav(),
                "Master"        => ShowMasterNav(),
                _               => new LoginPage()
            };
        }

        private ServicesPage ShowUserNav()
        {
            btnNavServices.IsVisible   = true;
            btnNavMyBookings.IsVisible = true;
            btnNavBalance.IsVisible    = true;
            btnNavReviews.IsVisible    = true;
            btnLogout.IsVisible        = true;
            return new ServicesPage();
        }

        private ModServicesPage ShowModeratorNav()
        {
            btnNavModServices.IsVisible = true;
            btnNavCollections.IsVisible = true;
            btnNavMasters.IsVisible     = true;
            btnLogout.IsVisible         = true;
            return new ModServicesPage();
        }

        private UsersPage ShowAdminNav()
        {
            btnNavUsers.IsVisible     = true;
            btnNavEmployees.IsVisible = true;
            btnLogout.IsVisible       = true;
            return new UsersPage();
        }

        private MasterClientsPage ShowMasterNav()
        {
            btnNavMasterClients.IsVisible  = true;
            btnNavMasterServices.IsVisible = true;
            btnNavQualification.IsVisible  = true;
            btnLogout.IsVisible            = true;
            return new MasterClientsPage();
        }

        private void HideAllNavButtons()
        {
            btnNavServices.IsVisible       = false;
            btnNavMyBookings.IsVisible     = false;
            btnNavBalance.IsVisible        = false;
            btnNavReviews.IsVisible        = false;
            btnNavModServices.IsVisible    = false;
            btnNavCollections.IsVisible    = false;
            btnNavMasters.IsVisible        = false;
            btnNavUsers.IsVisible          = false;
            btnNavEmployees.IsVisible      = false;
            btnNavMasterClients.IsVisible  = false;
            btnNavMasterServices.IsVisible = false;
            btnNavQualification.IsVisible  = false;
            btnLogout.IsVisible            = false;
        }

        private void BtnMinimize_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            WindowState = WindowState.Minimized;
        }

        private async void BtnClose_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            var box = MessageBoxManager.GetMessageBoxStandard(
                "Выход",
                "Вы уверены, что хотите выйти?",
                ButtonEnum.YesNo);
            var result = await box.ShowAsync();
            if (result == ButtonResult.Yes)
                Close();
        }

        // User nav handlers
        private void BtnNavServices_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new ServicesPage();

        private void BtnNavMyBookings_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new MyBookingsPage();

        private void BtnNavBalance_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new BalancePage();

        private void BtnNavReviews_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new ReviewsPage();

        // Moderator nav handlers
        private void BtnNavModServices_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new ModServicesPage();

        private void BtnNavCollections_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new CollectionsPage();

        private void BtnNavMasters_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new MastersPage();

        // Admin nav handlers
        private void BtnNavUsers_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new UsersPage();

        private void BtnNavEmployees_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new EmployeesPage();

        // Master nav handlers
        private void BtnNavMasterClients_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new MasterClientsPage();

        private void BtnNavMasterServices_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new MasterServicesPage();

        private void BtnNavQualification_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
            => MainContent.Content = new MasterQualificationPage();

        // Logout handler
        private void BtnLogout_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
        {
            CurrentUser = null;
            HideAllNavButtons();
            MainContent.Content = new LoginPage();
        }
    }
}
