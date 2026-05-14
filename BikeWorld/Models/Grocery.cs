namespace BikeWorld.Models
{
    public class Grocery
    {
        public int Id { get; set; }
        public string ClientId { get; set; }
        public Client Clients { get; set; }
        public int ProductId { get; set; }
        public Product Products { get; set; }
        public int Quantity { get; set; }
        public DateTime DateRegOn { get; set; }
    }
}
