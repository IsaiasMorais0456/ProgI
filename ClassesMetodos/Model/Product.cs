namespace Model
{
    public class Product
    {
        #region Properties
        public int Id { get; set; }
        public string? Name { get; set; }
        public double Price{ get; set; }
        #endregion 

        #region Constructors
        public Product()
        {
        }
        public Product(int id, string? name, double price)
        {
            Id = id;
            Name = name;
            Price = price;
        }
        #endregion

        /// <summary>
        /// Valida-se nome é vazio e valor é <= 0
        /// </summary>
        /// <returns>Boolean</returns>
        #region Validation

        public bool Validate()
        {
            if(string.IsNullOrEmpty(Name)) return false;
            if (Price <= 0) return false;
           
            return true;
        }
        #endregion

    }
}
