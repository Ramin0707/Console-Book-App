using Book_Application.Data;
using Book_Application.Helpers;
using Book_Application.Models;
using Book_Application.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book_Application.Controllers
{
    internal class AutorController
    {
        AutorService _service;
        
        public AutorController()
        {
            _service = new();
            

        }

        public void  Create()
        {
            Console.WriteLine("Enter Autor fullname");
            string fullName = CheckInputs.CheckInputToEmpty();

            Console.WriteLine("Enter Autor e-mail");
            string eMail = CheckInputs.Checkmail();

            Console.WriteLine("Enter Autor adress");
            string adress = CheckInputs.CheckInputToEmpty();

            int age ;

            while (true)
            {
                Console.WriteLine("Enter Autor age");
                age = CheckInputs.TryConvertToInt();
                if (age < 5 || age > 120)
                {
                    "Age must be betwen 5 and 120".ShowError();
                }
                else break;
            }

            Autor autor = new()
            {
                Fullname = fullName,
                Age = age,
                Email = eMail,
                Adress = adress,
                CreateDate= DateTime.Now
            };


            _service.Create(autor);

            "Autor Created".ShowNotice();
            



        }
        public void GetAll()
        {

            try
            {
                if (DbContext.autors.Length == 0)
                {
                    throw new AppExceptions("The autors  was not found!");
                }
                else
                {
                        Autor[] autors=_service.GetAll();
                    
                        autors.ShowAutors();
                    

                }
            }
            catch (AppExceptions ex)
            {

                ex.Message.ShowError();
            }


        }

        public void GetByID()
        {
            Console.WriteLine("Enter autor id");
            int id = CheckInputs.TryConvertToInt();
             Autor autor = _service.GetByID(id);
            try
            {
                if (autor == null) { throw new AppExceptions("Autor was not found!"); }
                autor.ShowAutor();
            }
            catch (AppExceptions ex)
            {

                ex.Message.ShowError();
            }

        }
        public void SearchByFullName()
        {

            Console.WriteLine("Enter autor fullname");
            string name = CheckInputs.CheckInputToEmpty();
            Autor[] autors = _service.searchByFullName(name);

            try
            {
                if (autors.Length == 0)
                {
                    throw new AppExceptions("Autors were not found!");
                }
               
                    autors.ShowAutors();
                
            }
            catch (AppExceptions ex)
            {

                ex.Message.ShowError();
            }

        }


        public void FilterByAge()
        {
            Console.WriteLine("Enter autor age");
            int age = CheckInputs.TryConvertToInt();

            Autor[] autorsAge = _service.FilterByAge(age);

            try
            {
                if (autorsAge.Length == 0)
                {

                    throw new AppExceptions("No  autors were found! ");
                }
                else
                {
                    
                
                        autorsAge.ShowAutors();
                   
                }

            }
            catch (AppExceptions ex)
            {

                ex.Message.ShowError();
            }

        }

        public void FilterByAdress()
        {
            Console.WriteLine("Enter autor adress");
            string adress = CheckInputs.CheckInputToEmpty();

            Autor[] autors = _service.FilterByAdress(adress);

            try
            {
                if (autors.Length == 0)
                {

                    throw new AppExceptions("No  autors were found ");
                }
                else
                {
                    
                        autors.ShowAutors();
                    
                }

            }
            catch (AppExceptions ex)
            {

                ex.Message.ShowError();
            }

        }


        public void Delete()
        {
            Console.WriteLine("Enter autor id");
            int id = CheckInputs.TryConvertToInt();
            Autor autor = _service.GetByID(id);

            try
            {
                if (autor == null) { throw new AppExceptions("No Autor were found"); }
                else {
                    Book[] books = DbContext.books;
                    DbContext.books = DbContext.books.Where(book => book.Autor.ID != id).ToArray();                  
                    _service.Delete(id);
                    $"Autor with id  {id} deleted".ShowNotice();
                    $"Books of autor {autor.Fullname} deleted!".ShowNotice();
                
                }

            }
            catch (AppExceptions ex)
            {

                ex.Message.ShowError();            }

           


        }



    }
}
