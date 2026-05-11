using ContactBook.Model;
using System.Windows;
using System.Windows.Controls;

namespace ContactBook.View
{
    public partial class ContactWindow : Window
    {
        public Contact Contact { get; private set; }

        public ContactWindow(Contact contactToEdit)
        {
            InitializeComponent();
            Contact = contactToEdit ?? new Contact();
            LoadData();
        }

        private void LoadData()
        {
            txtName.Text = Contact.Name;
            txtPhone.Text = Contact.Phone;
            txtEmail.Text = Contact.Email;
            dpBirthDate.SelectedDate = Contact.BirthDate;
            chkFavorite.IsChecked = Contact.IsFavorite;

            // Установка категории в ComboBox
            foreach (ComboBoxItem item in cmbCategory.Items)
                if (item.Content.ToString() == Contact.Category)
                    cmbCategory.SelectedItem = item;
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Поле ФИО обязательно для заполнения.", "Ошибка ввода",
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            Contact.Name = txtName.Text.Trim();
            Contact.Phone = txtPhone.Text.Trim();
            Contact.Email = txtEmail.Text.Trim();
            Contact.Category = ((ComboBoxItem)cmbCategory.SelectedItem)?.Content.ToString();
            Contact.BirthDate = dpBirthDate.SelectedDate;
            Contact.IsFavorite = chkFavorite.IsChecked == true;

            DialogResult = true;
            Close();
        }
    }
}