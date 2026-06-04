namespace Lab10.Models
{
    public class Detail
    {
        public int DetailID { get; set; }
        public int Amount { get; set; }
        public double Price { get; set; }
        public double SubTotal { get; set; }
        public bool Estado { get; set; } = true;

        public int ProductID { get; set; }
        public Product Product { get; set; } = null!;

        public int InvoiceID { get; set; }
        public Invoice Invoice { get; set; } = null!;
    }
}
