using lab7.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab7.VIewModel
{
    public class BookDTO
    {
        public string BookTitle { get; set; }
        public int BookId { get; set; }
        public int Authorid { get; set; }
        public string AuthorName { get; set; }

        public override string ToString()
        {
            return $"{BookTitle} by {AuthorName}";
        }
    }
}
