using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Transpro.Models
{
    internal class DatabaseFile
    {
        public string FileName { get; set; }
        public string FullName { get; set; }
        public string Extension { get; set; }
        public string FullPath { get; set; }
        public int Id { get; set; }
    }
}
