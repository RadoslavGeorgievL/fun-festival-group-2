using Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IAddressManager
    {
        Address CreateAddress(Address address);

        bool UpdateAddress(Address address);

        bool DeleteAddress(Guid addressId);

        Address GetAddressById(Guid addressId);

        List<Address> GetAllAddresses();
    }
}