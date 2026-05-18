using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab3
{
    public class Ebook : Book
    {
        public double FileSizeMB { get; set; }

        public override string GetInfo()
        {
            return $"Ebook: {Title}, Size: {FileSizeMB} MB";
        }
    }
}
