using Book_Application.Data;
using Book_Application.Helpers;
using Book_Application.Models;
using Book_Application.Services;
using Spectre.Console;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Book_Application.Controllers
{
    internal class BookControllers
    {
        BookService _service;
        
        public BookControllers()
        {
            _service = new BookService();
            
        }

        public void Create()
        {
            Console.WriteLine("Enter the name of the book");
            string name = CheckInputs.CheckInputToEmpty();

            Console.WriteLine("Enter the color of the book");
            string color = CheckInputs.CheckInputToEmpty();

            Console.WriteLine("Enter Autor ID");
            int autorID = CheckInputs.TryConvertToInt();

            var autor = DbContext.autors.FirstOrDefault(a=>a.ID==autorID);
            try
            {
                if (autor == null)
                {
                   
                    throw new AppExceptions("The autor not found!");
                }
                
            }
            catch (AppExceptions e)
            {

                Console.WriteLine(e.Message);
            }
            Book newBook = new()
            {
                Name = name,
                Color = color,
                Autor=autor
            };

            _service.Create(newBook);
            "Book Created!".ShowNotice();
           


        }

        public void GetAll() {

            try
            {

                var books = _service.GetAll();
               

                if (books.Length == 0)
                {

                    throw new AppExceptions("Books are not  found!");
                }
                
               

                     books.ShowBooks();
                


                
            }
            catch (AppExceptions ex)
            {

                ex.Message.ShowError();
            }

          
        
        }

        public void Delete()
        {
            Console.WriteLine("Enter book ID");
            int id=CheckInputs.TryConvertToInt();

            Book book = DbContext.books.FirstOrDefault(book=>book.ID==id);


            try
            {
                if (book == null) { throw new AppExceptions("Book was not found!"); }
                else
                {
                    _service.Delete(id);
                    "Book was deleted!".ShowNotice();
                }
            }
            catch (AppExceptions ex)
            {
                ex.Message.ShowError();
            }
        }

        public void FilterByAutor()
        {
            Console.WriteLine("Enter autor full Name");
            string fullName = CheckInputs.CheckInputToEmpty();

            Book[] books=_service.FilterByAutor(fullName);

            try
            {
                if (books.Length == 0)
                {
                    throw new AppExceptions("No books were found");
                }
                else
                {
                    _service.FilterByAutor(fullName);
                    
                        books.ShowBooks();
                    
                    
                 }
            }
            catch (AppExceptions ex)
            {

                ex.Message.ShowError();
            }
            
        }
        public void FilterByColor()
        {
            Console.WriteLine("Enter book color");
            string color=CheckInputs.CheckInputToEmpty();

            Book[] bookColor = _service.FilterByColor(color);

            try
            {
                if (bookColor.Length == 0) {

                    throw new AppExceptions("No  books were found ");
                }
                else
                {

                    bookColor.ShowBooks();
                    
                }

            }
            catch (AppExceptions ex)
            {

                ex.Message.ShowError();
            }

        }

        public void GetByID()
        {
            Console.WriteLine("Enter book id");
            int id = CheckInputs.TryConvertToInt();
            Book book=_service.GetByID(id);
            try
            {
                if (book == null) { throw new AppExceptions("Book was not found!"); }
                book.ShowBook();
            }
            catch (AppExceptions ex)
            {

                ex.Message.ShowError();
            }
            
        }

        public void SearchByName()
        {

            Console.WriteLine("Enter Book name");
            string name=CheckInputs.CheckInputToEmpty();
            Book[] books=   _service.SearchByName(name);

            try
            {
                if (books.Length == 0)
                {
                    throw new AppExceptions("Books were not found!");
                }
                
                    books.ShowBooks();
                
            }
            catch (AppExceptions ex)
            {

                ex.Message.ShowError();
            }

        }



    }
}
