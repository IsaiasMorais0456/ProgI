using System;
using System.Collections.Generic;
using System.Text;

namespace Model
{
    public class Address
    {
        #region Properties
        public int Id { get; set; }
        public string? Street { get; set; }
        public string? Number { get; set; }
        public string? City { get; set; }
        public string? PostalCode { get; set; }
        public string? Contry { get; set; }
        public string? FederalState { get; set; }
        #endregion

        #region Constructors
        public Address(int id, string? street, string? number, string? city, string? postalCode, string? contry, string? federalState)
        {
            Id = id;
            Street = street;
            Number = number;
            City = city;
            PostalCode = postalCode;
            Contry = contry;
            FederalState = federalState;
        }
        #endregion
    }
}
