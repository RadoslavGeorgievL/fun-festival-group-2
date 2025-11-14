using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    public class Role
    {
        public Role(string name)
        {
            this.name = name;
        }

        public int id { get; set; }
        public string name { get; set; }
    }
}