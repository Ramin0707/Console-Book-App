using Book_Application.Data;
using Book_Application.Models;
using Book_Application.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace Book_Application.Services
{
    internal class BookService : IBookInterface
    {
        public static int IdCounter = 0;       

        public void Create(Book book)
        {
            Array.Resize(ref DbContext.books, DbContext.books.Length+1);
            DbContext.books[DbContext.books.Length - 1] = book;
            book.CreateDate = DateTime.Now;
            book.ID = IdCounter++;
        }

        public void Delete(int id)
        {
            DbContext.books= DbContext.books.Where(book => book.ID != id).ToArray();
        }

        public Book[] FilterByAutor(string fullName)
        {
            return DbContext.books.Where(book => book.Autor.Fullname.ToLower() == fullName.ToLower()).ToArray();
            
        }

        public Book[] FilterByColor(string color)
        {
            return DbContext.books.Where(book=>book.Color==color).ToArray();
        }

        public Book[] GetAll()
        {

            return DbContext.books;
        }

        public Book GetByID(int id)
        {
            return DbContext.books.FirstOrDefault(book => book.ID == id);
        }


        public Book[] SearchByName(string name)
        {
            return DbContext.books.Where(book => book.Name.ToLower().Contains(name.ToLower())).ToArray();
        }
    }
}
