using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryApp
{
    internal class Category
    {
        public int Id { get; set; }

        [Required]
        [StringLength(50)]
        public string? CategoryName { get; set; }

        public int FloorNumber { get; set; }

        public virtual ICollection<Book> Books { get; set; } = new List<Book>();
    }
}