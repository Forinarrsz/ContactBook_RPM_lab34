using System;

namespace ContactBook.Model
{
    public class Contact
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Category { get; set; }
        public DateTime? BirthDate { get; set; }
        public bool IsFavorite { get; set; }
    }
}