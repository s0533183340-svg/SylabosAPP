global using Entities;
using DAL;
using System;
using System.Collections.Generic;
using System.Text;



namespace BL
{
    public class BookBL
    {
        private readonly BookDAL _dal = new();

        public List<Book> GetAll() => _dal.GetAll();
        public void AddNew(Book book) => _dal.AddNew(book);
    }
}
