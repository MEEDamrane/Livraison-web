using glovo_AM.Models.Commande;
using glovo_AM.Models.Restaurant;
using glovo_AM.Models.Users;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace glovo_AM.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Admin> Admins { get; set; }

        public DbSet<Restaurant> Restaurants { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<Livreur> Livreurs { get; set; }
        public DbSet<Plat> Plats { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
        }
    }
}
