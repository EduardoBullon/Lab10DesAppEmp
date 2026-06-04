namespace Lab10.Models
{
    public class Product
    {
        public int ProductID { get; set; }
        public string Name { get; set; } = string.Empty;
        public double Price { get; set; }
        public bool Estado { get; set; } = true;

        public ICollection<Detail> Details { get; set; } = new List<Detail>();
    }
}
