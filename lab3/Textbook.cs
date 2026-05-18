using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public class Textbook : Book
    {
        public string Subject { get; set; }

        public override string GetInfo()
        {
            return $"Textbook: {Title}, Subject: {Subject}";
        }
    }
}
