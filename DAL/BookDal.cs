using System;
using System.Collections.Generic;
using System.Text;

namespace DAL
{
    public class BookDAL
    {
        public List<Book> GetAll()
        {
            using var db = new LibraryContext();
            return db.Books.ToList();
        }

        public void AddNew(Book book)
        {
            using var db = new LibraryContext();
            db.Books.Add(book);
            db.SaveChanges();
        }
    }
}
