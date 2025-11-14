using Classes;
using Interfaces;
using System;
using System.Collections.Generic;

namespace Managers
{
    public class AddressManager : IAddressManager
    {
        private readonly IAddressManager _addressManager;

        public AddressManager(IAddressManager addressManager)
        {
            _addressManager = addressManager;
        }

        public Address CreateAddress(Address address)
        {
            return _addressManager.CreateAddress(address);
        }

        public bool UpdateAddress(Address address)
        {
            return _addressManager.UpdateAddress(address);
        }

        public bool DeleteAddress(Guid addressId)
        {
            return _addressManager.DeleteAddress(addressId);
        }

        public Address GetAddressById(Guid addressId)
        {
            return _addressManager.GetAddressById(addressId);
        }

        public List<Address> GetAllAddresses()
        {
            return _addressManager.GetAllAddresses();
        }
    }
}