using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book_Application.Models
{
    internal class Book:BaseEntity
    {
        public string Name { get; set; }
        public string Color { get; set; }
        public Autor Autor { get; set; }

    }
}
