using Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IFestivalManager
    {
        public Festival GetFestivalByID(Guid id);
        public Festival CreateFestival(Festival festival);
        public Festival UpdateFestival(Festival festival);
    }
}
