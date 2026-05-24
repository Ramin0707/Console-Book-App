using Book_Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Book_Application.Services.Interfaces
{
    internal interface IBookInterface
    {
        void Create(Book book);
        void Delete(int id);
        Book[] GetAll();
        Book GetByID(int id);
        Book[] FilterByColor(string color);
        Book[] SearchByName(string name);
        Book[] FilterByAutor(string fullName);


    }
}
