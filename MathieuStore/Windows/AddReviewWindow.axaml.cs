using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;
using Microsoft.EntityFrameworkCore;

namespace MathieuStore.Windows
{
    public partial class AddReviewWindow : Window
    {
        public AddReviewWindow()
        {
            InitializeComponent();
            cbTargetType.ItemsSource = new List<string> { "Услуга", "Мастер" };
            cbTargetType.SelectedIndex = 0;
            LoadTargets("Услуга");
        }

        private void CbTargetType_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            var selected = cbTargetType.SelectedItem as string ?? "Услуга";
            LoadTargets(selected);
        }

        private void LoadTargets(string targetType)
        {
            if (targetType == "Услуга")
            {
                cbTarget.ItemsSource = App.DbContext.Services.ToList();
                cbTarget.DisplayMemberBinding = new Avalonia.Data.Binding("Name");
            }
            else
            {
                cbTarget.ItemsSource = App.DbContext.Masters.Include(m => m.User).ToList();
                cbTarget.DisplayMemberBinding = new Avalonia.Data.Binding("User.FullName");
            }
            cbTarget.SelectedIndex = -1;
        }

        private void BtnSave_Click(object? sender, RoutedEventArgs e)
        {
            if (cbTarget.SelectedItem == null)
            {
                tbError.Text = "Выберите объект отзыва";
                tbError.IsVisible = true;
                return;
            }

            if (nudRating.Value < 1 || nudRating.Value > 5)
            {
                tbError.Text = "Рейтинг должен быть от 1 до 5";
                tbError.IsVisible = true;
                return;
            }

            tbError.IsVisible = false;

            var targetType = (string)cbTargetType.SelectedItem!;
            int? serviceId = null;
            int? masterId = null;

            if (targetType == "Услуга")
                serviceId = ((Service)cbTarget.SelectedItem!).Id;
            else
                masterId = ((Master)cbTarget.SelectedItem!).Id;

            var review = new Review
            {
                UserId     = MainWindow.CurrentUser!.Id,
                TargetType = targetType,
                ServiceId  = serviceId,
                MasterId   = masterId,
                Rating     = (short)nudRating.Value!,
                Comment    = tbComment.Text,
                CreatedAt  = DateTime.UtcNow
            };

            App.DbContext.Reviews.Add(review);
            App.DbContext.SaveChanges();
            Close();
        }

        private void BtnCancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
