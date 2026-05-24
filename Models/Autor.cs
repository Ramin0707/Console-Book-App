using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book_Application.Models
{
    internal class Autor:BaseEntity
    {
        public string Fullname { get; set; }
        public string Email { get; set; }
        public string Adress { get; set; }
        public int Age { get; set; }
    }
}
