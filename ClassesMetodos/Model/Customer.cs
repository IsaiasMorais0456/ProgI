namespace Model
{
    public class Customer
    {
        #region Atribute
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? LastName { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public Address? HomeAddress { get; set; }
        public Address ShippingAddress { get; set; } = null!;
        #endregion

        #region Constructors
        public Customer()
        {
        }
        public Customer(int id, string? name, string? lastName, string? email, string? phone, Address? homeAddress, Address shippingAddress)
        {
            Id = id;
            Name = name;
            LastName = lastName;
            Email = email;
            Phone = phone;
            HomeAddress = homeAddress;
            ShippingAddress = shippingAddress;
        }
        #endregion

        #region Validation

        public bool Validate()
        {
            if (string.IsNullOrWhiteSpace(LastName)) return false;
            if (string.IsNullOrWhiteSpace(Email)) return false;
            if (string.IsNullOrWhiteSpace(Phone)) return false;

            return true;
        }
        #endregion
    }
}
