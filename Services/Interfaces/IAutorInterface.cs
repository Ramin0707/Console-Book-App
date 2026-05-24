using Book_Application.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book_Application.Services.Interfaces
{
    internal interface IAutorInterface
    {
        void Create(Autor autor);
        void Delete(int id);
        Autor[] GetAll();
        Autor GetByID(int id);
        Autor[] FilterByAge(int age);
        Autor[] FilterByAdress(string adress);
        Autor[] searchByFullName(string fullname);

    }
}
