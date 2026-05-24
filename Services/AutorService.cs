using Book_Application.Data;
using Book_Application.Models;
using Book_Application.Services.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book_Application.Services
{
    internal class AutorService : IAutorInterface
    {
        DbContext _db;
        static int idCounter = 0;
        public AutorService()
        {
            _db = new();
        }



        public void Create(Autor autor)
        {
            Array.Resize(ref DbContext.autors,DbContext.autors.Length+1);

            DbContext.autors[DbContext.autors.Length - 1] = autor;

            autor.ID=idCounter++;
        }

        public void Delete(int id)
        {
            DbContext.autors = DbContext.autors.Where(autor => autor.ID != id).ToArray();
        }

        public Autor[] FilterByAdress(string adress)
        {
            return DbContext.autors.Where(a => a.Adress.ToLower() == adress.ToLower()).ToArray();
        }

        public Autor[] FilterByAge(int age)
        {
            return DbContext.autors.Where(a => a.Age == age).ToArray();

        }

        public Autor[] GetAll()
        {
            return DbContext.autors;
        }

        public Autor GetByID(int id)
        {
           return DbContext.autors.FirstOrDefault(a => a.ID == id);
        }

        public Autor[] searchByFullName(string fullname)
        {
            return DbContext.autors.Where(a=>a.Fullname.ToLower().Contains(fullname.ToLower())).ToArray();
        }
    }
}
