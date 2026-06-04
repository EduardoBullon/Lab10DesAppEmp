namespace Lab10.Models
{
    public class Invoice
    {
        public int InvoiceID { get; set; }
        public DateTime Date { get; set; }
        public string InvoiceNumber { get; set; } = string.Empty;
        public double Total { get; set; }
        public bool Estado { get; set; } = true;

        public int CustomerID { get; set; }
        public Customer Customer { get; set; } = null!;

        public ICollection<Detail> Details { get; set; } = new List<Detail>();
    }
}
