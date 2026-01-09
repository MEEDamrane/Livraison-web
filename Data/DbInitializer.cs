using glovo_AM.Models.Commande;
using glovo_AM.Models.Restaurant;
using glovo_AM.Models.Users;

namespace glovo_AM.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // ---------------- Livreurs ----------------
            if (!context.Livreurs.Any())
            {
                var livreurs = new Livreur[]
                {
                    new Livreur { Nom = "Amrane", Prenom = "Mohamed", Telephone = "0600000001", Ville = "Casablanca", Disponible = true },
                    new Livreur { Nom = "Khalid", Prenom = "El Youssfi", Telephone = "0600000002", Ville = "Rabat", Disponible = false },
                    new Livreur { Nom = "Sara", Prenom = "Benali", Telephone = "0600000003", Ville = "Casablanca", Disponible = true },
                    new Livreur { Nom = "Youssef", Prenom = "Aziz", Telephone = "0600000004", Ville = "Marrakech", Disponible = true },
                    new Livreur { Nom = "Nadia", Prenom = "Hassan", Telephone = "0600000005", Ville = "Fès", Disponible = false }
                };
                context.Livreurs.AddRange(livreurs);
                context.SaveChanges();
            }

            // ---------------- Restaurants ----------------
            if (!context.Restaurants.Any())
            {
                var restaurants = new Restaurant[]
                {
                    new Restaurant { Nom = "Pizza Palace", Adresse = "123 Rue Centrale", Ville = "Casablanca", Telephone = "0600000001", Description = "Pizzas délicieuses" },
                    new Restaurant { Nom = "Burger King", Adresse = "45 Avenue Maroc", Ville = "Rabat", Telephone = "0600000002", Description = "Burgers rapides" },
                    new Restaurant { Nom = "Sushi World", Adresse = "22 Rue Japon", Ville = "Casablanca", Telephone = "0600000003", Description = "Sushis frais" },
                    new Restaurant { Nom = "Tacos Express", Adresse = "5 Rue Mexico", Ville = "Marrakech", Telephone = "0600000004", Description = "Tacos épicés" },
                    new Restaurant { Nom = "Chez Samira", Adresse = "10 Rue Medina", Ville = "Fès", Telephone = "0600000005", Description = "Cuisine traditionnelle marocaine" }
                };
                context.Restaurants.AddRange(restaurants);
                context.SaveChanges();
            }

            // ---------------- Commandes ----------------
            if (!context.Commandes.Any())
            {
                var commandes = new Commande[]
                {
                    new Commande { NomClient = "Alice", RestaurantId = 1, Details = "1 Pizza Margherita", Statut = StatutCommande.EnCours, LivreurId = 1 },
                    new Commande { NomClient = "Bob", RestaurantId = 2, Details = "2 Burgers Cheese", Statut = StatutCommande.Livre, LivreurId = 2 },
                    new Commande { NomClient = "Charlie", RestaurantId = 3, Details = "3 Sushis saumon", Statut = StatutCommande.EnCours, LivreurId = 3 },
                    new Commande { NomClient = "Dina", RestaurantId = 4, Details = "Tacos au poulet", Statut = StatutCommande.Annule },
                    new Commande { NomClient = "Samir", RestaurantId = 5, Details = "Couscous royal", Statut = StatutCommande.Livre, LivreurId = 4 },
                    new Commande { NomClient = "Leila", RestaurantId = 1, Details = "Pizza 4 fromages", Statut = StatutCommande.EnCours, LivreurId = 1 },
                    new Commande { NomClient = "Hassan", RestaurantId = 2, Details = "Burger double", Statut = StatutCommande.EnCours },
                    new Commande { NomClient = "Fatima", RestaurantId = 3, Details = "Sushi mixte", Statut = StatutCommande.Livre, LivreurId = 3 },
                    new Commande { NomClient = "Rachid", RestaurantId = 4, Details = "Tacos végétarien", Statut = StatutCommande.Annule },
                    new Commande { NomClient = "Nadia", RestaurantId = 5, Details = "Tagine poulet", Statut = StatutCommande.EnCours }
                };
                context.Commandes.AddRange(commandes);
                context.SaveChanges();
            }
        }
    }
}
