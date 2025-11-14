using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class DAL
    {
        private string connectionString = "Server=mssqlstud.fhict.local;Database=dbi529670_funfestiva;User Id=dbi529670_funfestiva;Password=FunFestival420!;";

        public string GetConnectionString() => this.connectionString;
    }
}
