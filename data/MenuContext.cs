using Microsoft.EntityFrameworkCore;
using menu.Models;

namespace menu.data
{
    public class menuContext:DbContext
    {
        public menuContext(DbContextOptions<menuContext>options):base(options)
        { 
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DishIngredient>().HasKey(di=>new
                {
                di.DishId,
                    di.IngredientId
            });
            modelBuilder.Entity<DishIngredient>().HasOne(d => d.Dish).WithMany(di => di.DishIngredients).HasForeignKey(d => d.DishId);
            modelBuilder.Entity<DishIngredient>().HasOne(i => i.Ingredient).WithMany(di => di.DishIngredients).HasForeignKey(i => i.IngredientId);


            modelBuilder.Entity<Dish>().HasData(
                new Dish { Id = 1, Name = "Margheritta", Price = 49, ImageUrl = "https://imgs.search.brave.com/2tqdTgoDmG8ycZwiOkVQ7Y2RMit01Lu_QGNuptrFx9c/rs:fit:500:0:1:0/g:ce/aHR0cHM6Ly93d3cu/c2h1dHRlcnN0b2Nr/LmNvbS9zaHV0dGVy/c3RvY2svcGhvdG9z/LzY1NjE0NDEwNC9k/aXNwbGF5XzE1MDAv/c3RvY2stcGhvdG8t/cGl6emEtbWFyZ2hl/cml0YS02NTYxNDQx/MDQuanBn" }
                );
            modelBuilder.Entity<Ingredient>().HasData(
               new Ingredient { Id = 1, Name = "tomato Sauce" },
               new Ingredient { Id = 2, Name = "Mozzareilla" }
               );
            modelBuilder.Entity<DishIngredient>().HasData(
                new DishIngredient { DishId=1,IngredientId=1},
                 new DishIngredient { DishId = 1, IngredientId = 2 }
                 );


            base.OnModelCreating(modelBuilder);
        }
        public DbSet<Dish>Dishes { get; set; }
        public DbSet<Ingredient> Ingredients { get; set; }
        public DbSet<DishIngredient>DishIngredients { get; set; }
    }
}
