using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace LibraryApp
{
    internal class Book
    {
        public int BookId { get; set; }
        [Required]
        [StringLength(35)]
        public string? Title { get; set; }
        public string? Author { get; set; }
        public int PageCount { get; set; }

        public int CategoryId { get; set; }
        public virtual Category Category { get; set; }

        public virtual ICollection<Chapter> Chapters { get; set; }
    }
}