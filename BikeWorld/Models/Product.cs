using Microsoft.Identity.Client;

namespace BikeWorld.Models
{

    public enum MaterialType
    {
        Aluminum,
        Carbon,
        Steel,
        Titanium,
        Composite
    }
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int TypeVeloId { get; set; }
        public TypeVelo TypeVelos { get; set; }
        public string Trade { get; set; }
        public MaterialType Material { get; set; }
        public string Accessories { get; set; }
        public string Image { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }
        public string Description { get; set; }
        public DateTime DateRegOn { get; set; }
        public ICollection<Grocery> Groceries { get; set; }
    }
}
