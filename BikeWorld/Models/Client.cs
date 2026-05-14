using Microsoft.AspNetCore.Identity;

namespace BikeWorld.Models
{
    public class Client: IdentityUser
    {
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Address { get; set; } 
        public DateTime DateRegOn { get; set; }
        public ICollection<Grocery> Groceries { get; set; }
    }
}
