using Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IDBRole
    {
        void Add(Role role);

        void Update(Role role);

        void Delete(int id);

        Role GetById(int id);

        List<Role> GetAll();
    }
}