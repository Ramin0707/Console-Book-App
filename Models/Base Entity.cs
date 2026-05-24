using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Book_Application.Models
{
    internal class BaseEntity
    {
        public int ID { get; set; }
        public DateTime CreateDate {  get; set; }
    }
}
