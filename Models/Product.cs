namespace Tienda.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string name { get; set; } = "";
        public decimal price { get; set; }
        public int stock { get; set; }
        public bool? status { get; set; } 
    }
}
