using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;

namespace MathieuStore.Windows
{
    public partial class AddServiceWindow : Window
    {
        public AddServiceWindow()
        {
            InitializeComponent();
            cbCollection.ItemsSource = App.DbContext.Collections.ToList();
            cbCollection.DisplayMemberBinding = new Avalonia.Data.Binding("Name");

            cbCategory.ItemsSource = new List<string> { "Кастом", "Косплей" };
            cbCategory.SelectedIndex = 0;
        }

        private void CbCategory_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            UpdateImageList();
        }

        private void UpdateImageList()
        {
            var images = new List<string>();
            if (cbCategory.SelectedItem as string == "Кастом")
            {
                for (int i = 1; i <= 12; i++)
                    images.Add($"Pr{i}.jpg");
            }
            else
            {
                for (int i = 1; i <= 7; i++)
                    images.Add($"KL{i}.jpg");
            }
            cbImage.ItemsSource = images;
            cbImage.SelectedIndex = 0;
        }

        private void BtnSave_Click(object? sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tbName.Text))
            {
                tbError.Text = "Введите название услуги";
                tbError.IsVisible = true;
                return;
            }

            if (!decimal.TryParse(tbPrice.Text, out decimal price) || price <= 0)
            {
                tbError.Text = "Цена должна быть положительным числом";
                tbError.IsVisible = true;
                return;
            }

            if (cbCollection.SelectedItem is not Collection collection)
            {
                tbError.Text = "Выберите коллекцию";
                tbError.IsVisible = true;
                return;
            }

            tbError.IsVisible = false;

            var service = new Service
            {
                Name         = tbName.Text.Trim(),
                Description  = tbDescription.Text?.Trim(),
                Price        = price,
                Category     = (string)cbCategory.SelectedItem!,
                ImageFile    = cbImage.SelectedItem as string,
                CollectionId = collection.Id,
                CreatedAt    = DateTime.UtcNow,
                UpdatedAt    = DateTime.UtcNow
            };

            App.DbContext.Services.Add(service);
            App.DbContext.SaveChanges();
            Close();
        }

        private void BtnCancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
