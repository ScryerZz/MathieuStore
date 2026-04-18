using System;
using System.Collections.Generic;
using System.Linq;
using Avalonia.Controls;
using Avalonia.Interactivity;
using MathieuStore.Data;

namespace MathieuStore.Windows
{
    public partial class EditServiceWindow : Window
    {
        private readonly Service _service;
        private bool _suppressImageUpdate;

        public EditServiceWindow()
        {
            InitializeComponent();
            _service = null!;
        }

        public EditServiceWindow(Service service)
        {
            InitializeComponent();
            _service = service;

            cbCollection.ItemsSource = App.DbContext.Collections.ToList();
            cbCollection.DisplayMemberBinding = new Avalonia.Data.Binding("Name");

            cbCategory.ItemsSource = new List<string> { "Кастом", "Косплей" };

            tbName.Text        = service.Name;
            tbDescription.Text = service.Description;
            tbPrice.Text       = service.Price.ToString("F2");

            _suppressImageUpdate = true;
            cbCategory.SelectedItem = service.Category;
            _suppressImageUpdate = false;

            UpdateImageList();

            cbCollection.SelectedItem = cbCollection.Items
                .OfType<Collection>()
                .FirstOrDefault(c => c.Id == service.CollectionId);

            cbImage.SelectedItem = service.ImageFile;
        }

        private void CbCategory_SelectionChanged(object? sender, SelectionChangedEventArgs e)
        {
            if (!_suppressImageUpdate)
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

            _service.Name         = tbName.Text.Trim();
            _service.Description  = tbDescription.Text?.Trim();
            _service.Price        = price;
            _service.Category     = (string)cbCategory.SelectedItem!;
            _service.ImageFile    = cbImage.SelectedItem as string;
            _service.CollectionId = collection.Id;
            _service.UpdatedAt    = DateTime.UtcNow;

            App.DbContext.SaveChanges();
            Close();
        }

        private void BtnCancel_Click(object? sender, RoutedEventArgs e)
        {
            Close();
        }
    }
}
