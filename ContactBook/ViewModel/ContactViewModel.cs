using ContactBook.Model;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;

namespace ContactBook.ViewModel
{
    public class ContactViewModel : INotifyPropertyChanged
    {
        private ObservableCollection<Contact> _contacts;
        private ObservableCollection<Contact> _filteredContacts;
        private string _searchText;
        private string _selectedCategory = "Все";
        private bool _showFavoritesOnly;
        private int _contactCount;
        private readonly string _filePath = "contacts.json";

        public ObservableCollection<Contact> FilteredContacts
        {
            get => _filteredContacts;
            set { _filteredContacts = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public string SelectedCategory
        {
            get => _selectedCategory;
            set { _selectedCategory = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public bool ShowFavoritesOnly
        {
            get => _showFavoritesOnly;
            set { _showFavoritesOnly = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public int ContactCount
        {
            get => _contactCount;
            set { _contactCount = value; OnPropertyChanged(); }
        }

        public List<string> Categories { get; } = new List<string> { "Все", "Семья", "Работа", "Друзья", "Знакомые" };
        public ObservableCollection<string> GroupInfo { get; } = new ObservableCollection<string>();

        public RelayCommand AddCommand { get; }
        public RelayCommand EditCommand { get; }
        public RelayCommand DeleteCommand { get; }

        public ContactViewModel()
        {
            _contacts = new ObservableCollection<Contact>();
            _filteredContacts = new ObservableCollection<Contact>();

            AddCommand = new RelayCommand(AddContact);
            EditCommand = new RelayCommand(EditContact, p => p is Contact);
            DeleteCommand = new RelayCommand(DeleteContact, p => p is Contact);

            LoadData();
        }

        private void AddContact(object param)
        {
            var win = new View.ContactWindow(null);
            if (win.ShowDialog() == true)
            {
                var newContact = win.Contact;
                newContact.Id = _contacts.Count == 0 ? 1 : _contacts.Max(c => c.Id) + 1;
                _contacts.Add(newContact);
                SaveData();
                ApplyFilters();
            }
        }

        private void EditContact(object param)
        {
            if (param is Contact contact)
            {
                var win = new View.ContactWindow(contact);
                if (win.ShowDialog() == true)
                {
                    contact.Name = win.Contact.Name;
                    contact.Phone = win.Contact.Phone;
                    contact.Email = win.Contact.Email;
                    contact.Category = win.Contact.Category;
                    contact.BirthDate = win.Contact.BirthDate;
                    contact.IsFavorite = win.Contact.IsFavorite;
                    SaveData();
                    ApplyFilters();
                }
            }
        }

        private void DeleteContact(object param)
        {
            if (param is Contact contact)
            {
                if (MessageBox.Show($"Удалить контакт {contact.Name}?", "Подтверждение",
                    MessageBoxButton.YesNo, MessageBoxImage.Question) == MessageBoxResult.Yes)
                {
                    _contacts.Remove(contact);
                    SaveData();
                    ApplyFilters();
                }
            }
        }
        private void ApplyFilters()
        {
            var query = _contacts.AsEnumerable();
            if (!string.IsNullOrWhiteSpace(SearchText))
            {
                string search = SearchText.Trim().ToLower();
                query = query.Where(c =>
                    (c.Name != null && c.Name.ToLower().Contains(search)) ||
                    (c.Phone != null && c.Phone.ToLower().Contains(search))
                );
            }

            if (SelectedCategory != "Все")
                query = query.Where(c => c.Category == SelectedCategory);

            if (ShowFavoritesOnly)
                query = query.Where(c => c.IsFavorite);

            var filteredList = query.ToList();

            FilteredContacts.Clear();
            foreach (var c in filteredList)
                FilteredContacts.Add(c);

            ContactCount = filteredList.Count;

            var grouped = _contacts.GroupBy(c => c.Category ?? "Без категории")
                                   .Select(g => $"{g.Key}: {g.Count()}")
                                   .OrderBy(s => s);

            GroupInfo.Clear();
            foreach (var s in grouped)
                GroupInfo.Add(s);
        }

        private void LoadData()
        {
            if (File.Exists(_filePath))
            {
                try
                {
                    var json = File.ReadAllText(_filePath);
                    var list = JsonSerializer.Deserialize<List<Contact>>(json);
                    if (list != null)
                        _contacts = new ObservableCollection<Contact>(list);
                }
                catch { _contacts.Clear(); }
            }
            ApplyFilters();
        }

        private void SaveData()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(_contacts, options);
            File.WriteAllText(_filePath, json);
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}