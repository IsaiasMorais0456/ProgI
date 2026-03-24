namespace SaleOrder
{
    public class Customer
    {
        public static int InstanceCount { get; set; }
        public int id { get; set; }
        public string? name { get; set; }
        public DateTime Birthdate {  get; set; }
        
        public Customer()
        {
            InstanceCount++;
        }

        public override string ToString()
        {
            return $@"
                Id:{this.id},
                Name: {this.name},
                BirthDate: {this.Birthdate.ToLongDateString()}
            ";
        }
    }
}
