namespace BikeWorld.Models
{
    public class TypeVelo
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public DateTime DateRegOn { get; set; }
        public ICollection<Product> Products { get; set; }

    }
}
