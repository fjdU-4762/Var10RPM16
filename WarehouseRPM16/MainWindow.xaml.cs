using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Microsoft.EntityFrameworkCore;
using WarehouseRPM16.Models;

namespace WarehouseRPM16.Views
{
    public partial class MainWindow : Window
    {
        private WarehouseSystemContext dbContext;
        private List<Supply> allSupplies;

        public MainWindow()
        {
            InitializeComponent();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                dbContext = new WarehouseSystemContext();
                allSupplies = dbContext.Supplies.OrderBy(s => s.Id).ToList();
                ApplyFilterAndSearch();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Исключение", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ApplyFilterAndSearch()
        {
            var query = allSupplies.AsEnumerable();

            string searchText = txtSearch.Text.Trim();
            if (!string.IsNullOrEmpty(searchText))
            {
                query = query.Where(s =>
                    s.SupplierNumber.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    s.LastName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    s.FirstName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    (s.MiddleName != null && s.MiddleName.Contains(searchText, StringComparison.OrdinalIgnoreCase)) ||
                    s.SupplierCity.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    s.PartName.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    s.PartColor.Contains(searchText, StringComparison.OrdinalIgnoreCase) ||
                    s.StorageCity.Contains(searchText, StringComparison.OrdinalIgnoreCase)
                );
            }

            string filterValue = txtFilterValue.Text.Trim();
            if (!string.IsNullOrEmpty(filterValue) && cmbFilterColumn.SelectedItem != null)
            {
                string column = (cmbFilterColumn.SelectedItem as ComboBoxItem)?.Content.ToString();
                query = query.Where(s =>
                {
                    switch (column)
                    {
                        case "Номер поставщика": return s.SupplierNumber.Contains(filterValue, StringComparison.OrdinalIgnoreCase);
                        case "Фамилия": return s.LastName.Contains(filterValue, StringComparison.OrdinalIgnoreCase);
                        case "Имя": return s.FirstName.Contains(filterValue, StringComparison.OrdinalIgnoreCase);
                        case "Город поставщика": return s.SupplierCity.Contains(filterValue, StringComparison.OrdinalIgnoreCase);
                        case "Название детали": return s.PartName.Contains(filterValue, StringComparison.OrdinalIgnoreCase);
                        case "Цвет": return s.PartColor.Contains(filterValue, StringComparison.OrdinalIgnoreCase);
                        case "Город хранения": return s.StorageCity.Contains(filterValue, StringComparison.OrdinalIgnoreCase);
                        default: return true;
                    }
                });
            }

            dataGrid.ItemsSource = query.ToList();
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            var editWindow = new EditWindow();
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                try
                {
                    var newSupply = editWindow.GetSupply();
                    dbContext.Supplies.Add(newSupply);
                    dbContext.SaveChanges();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при добавлении: {ex.Message}", "Исключение", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnEdit_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var selectedSupply = (Supply)dataGrid.SelectedItem;
            var editWindow = new EditWindow(selectedSupply);
            editWindow.Owner = this;
            if (editWindow.ShowDialog() == true)
            {
                try
                {
                    var updated = editWindow.GetSupply();
                    dbContext.Entry(selectedSupply).CurrentValues.SetValues(updated);
                    dbContext.SaveChanges();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при редактировании: {ex.Message}", "Исключение", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (dataGrid.SelectedItem == null)
            {
                MessageBox.Show("Выберите запись для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }
            var selectedSupply = (Supply)dataGrid.SelectedItem;
            if (MessageBox.Show($"Удалить поставку детали {selectedSupply.PartName} от {selectedSupply.LastName} {selectedSupply.FirstName}?",
                "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
            {
                try
                {
                    dbContext.Supplies.Remove(selectedSupply);
                    dbContext.SaveChanges();
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Ошибка при удалении: {ex.Message}", "Исключение", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilterAndSearch();
        }

        private void BtnFilter_Click(object sender, RoutedEventArgs e)
        {
            ApplyFilterAndSearch();
        }

        private void BtnClearFilter_Click(object sender, RoutedEventArgs e)
        {
            txtSearch.Clear();
            txtFilterValue.Clear();
            cmbFilterColumn.SelectedIndex = 0;
            ApplyFilterAndSearch();
        }

        private void RefreshMenuItem_Click(object sender, RoutedEventArgs e)
        {
            LoadData();
        }

        private void ExitMenuItem_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void AboutMenuItem_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("kkkkkkkkk");
        }
    }
}