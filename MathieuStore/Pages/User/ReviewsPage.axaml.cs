using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using MathieuStore.Windows;
using Microsoft.EntityFrameworkCore;

namespace MathieuStore.Pages.User
{
    public partial class ReviewsPage : UserControl
    {
        public ReviewsPage()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            dgReviews.ItemsSource = App.DbContext.Reviews
                .Include(r => r.Service)
                .Include(r => r.Master).ThenInclude(m => m!.User)
                .ToList();
        }

        private async void BtnAddReview_Click(object? sender, RoutedEventArgs e)
        {
            var win = new AddReviewWindow();
            await win.ShowDialog((Window)this.GetVisualRoot()!);
            LoadData();
        }
    }
}
