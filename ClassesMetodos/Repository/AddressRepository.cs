using Model;
using Repository.VirtualDatabase;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository
{
    public class AddressRepository : BaseRepository<Address>
    {
        public Address Create(Address address)
        {
            address.Id = GetNextId(address);
            MyData.Address.Add(address);
            return address;
        }

        public void Delete(Address address)
        {
            MyData.Address.Remove(address);
        }

        public void Update(Address address)
        {
            var _address = GetById(address.Id);

            _address.Street = address.Street;
            _address.Number = address.Number;
            _address.City = address.City;
            _address.PostalCode = address.PostalCode;
            _address.Country = address.Country;
            _address.FederalState = address.FederalState;
            _address.AddressType = address.AddressType;
        }

        public Address GetById(int id)
        {
            Address address = null;

            foreach (var a in MyData.Address)
                if (a.Id == id) return a;

            return address;
        }

        public List<Address> GetByFederalState(string federalState)
        {
            List<Address> addresses = new List<Address>();

            foreach (var a in MyData.Address)
                if (a.FederalState.ToLower().Contains(federalState.ToLower()))
                    addresses.Add(a);

            return addresses;
        }
    }
}
