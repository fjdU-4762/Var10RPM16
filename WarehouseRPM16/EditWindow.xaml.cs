using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using WarehouseRPM16.Models;

namespace WarehouseRPM16.Views
{
    public partial class EditWindow : Window
    {
        private Supply currentSupply;

        public EditWindow(Supply supply = null)
        {
            InitializeComponent();
            if (supply == null)
            {
                currentSupply = new Supply();
                Title = "Добавление записи";
            }
            else
            {
                currentSupply = new Supply
                {
                    Id = supply.Id,
                    SupplierNumber = supply.SupplierNumber,
                    LastName = supply.LastName,
                    FirstName = supply.FirstName,
                    MiddleName = supply.MiddleName,
                    SupplierCity = supply.SupplierCity,
                    PartName = supply.PartName,
                    PartColor = supply.PartColor,
                    PartWeight = supply.PartWeight,
                    StorageCity = supply.StorageCity
                };
                LoadDataToControls();
                Title = "Редактирование записи";
            }
        }

        private void LoadDataToControls()
        {
            txtSupplierNumber.Text = currentSupply.SupplierNumber;
            txtLastName.Text = currentSupply.LastName;
            txtFirstName.Text = currentSupply.FirstName;
            txtMiddleName.Text = currentSupply.MiddleName;
            txtSupplierCity.Text = currentSupply.SupplierCity;
            txtPartName.Text = currentSupply.PartName;
            txtPartColor.Text = currentSupply.PartColor;
            txtPartWeight.Text = currentSupply.PartWeight.ToString(CultureInfo.InvariantCulture);
            txtStorageCity.Text = currentSupply.StorageCity;
        }

        public Supply GetSupply()
        {
            return currentSupply;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtSupplierNumber.Text) ||
                    string.IsNullOrWhiteSpace(txtLastName.Text) ||
                    string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                    string.IsNullOrWhiteSpace(txtSupplierCity.Text) ||
                    string.IsNullOrWhiteSpace(txtPartName.Text) ||
                    string.IsNullOrWhiteSpace(txtPartColor.Text) ||
                    string.IsNullOrWhiteSpace(txtStorageCity.Text))
                {
                    MessageBox.Show("Все поля, кроме отчества, обязательны для заполнения.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                if (!decimal.TryParse(txtPartWeight.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal weight))
                {
                    MessageBox.Show("Вес детали должен быть числом.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                currentSupply.SupplierNumber = txtSupplierNumber.Text.Trim();
                currentSupply.LastName = txtLastName.Text.Trim();
                currentSupply.FirstName = txtFirstName.Text.Trim();
                currentSupply.MiddleName = txtMiddleName.Text.Trim();
                currentSupply.SupplierCity = txtSupplierCity.Text.Trim();
                currentSupply.PartName = txtPartName.Text.Trim();
                currentSupply.PartColor = txtPartColor.Text.Trim();
                currentSupply.PartWeight = weight;
                currentSupply.StorageCity = txtStorageCity.Text.Trim();

                DialogResult = true;
                Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Исключение", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }

        private void NumberValidationTextBox(object sender, TextCompositionEventArgs e)
        {
            e.Handled = !decimal.TryParse(e.Text, NumberStyles.Any, CultureInfo.InvariantCulture, out _) && e.Text != ".";
        }
    }
}