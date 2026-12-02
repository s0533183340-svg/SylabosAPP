using System;
using System.Collections.Generic;
using System.Text;

namespace DAL
{
    public class BookDAL
    {
        public List<Entities.Book> GetAll()
        {
            using var db = new LibraryContext();
            return db.Books.ToList();
        }

        public void AddNew(Entities.Book book)
        {
            using var db = new LibraryContext();
            db.Books.Add(book);
            db.SaveChanges();
        }
    }
}
