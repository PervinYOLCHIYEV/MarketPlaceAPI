using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace SmartMarketPlaceAPI.Data
{
    public class MarketAuthDbContext : IdentityDbContext
    {
        public MarketAuthDbContext(DbContextOptions<MarketAuthDbContext> options):base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            var adminId = "ec63f783-e06e-4004-b75b-45bacf8ede83";
            var userId = "ak73f783-e06d-4444-b66b-65bacf8ede83";

            var list = new List<IdentityRole>()
            {
                new IdentityRole()
                {
                    Id = adminId,
                   ConcurrencyStamp = adminId,
                   Name="Admin",
                   NormalizedName = "Admin".ToUpperInvariant()
                },
                new IdentityRole()
                {
                    Id= userId,
                    ConcurrencyStamp = userId,
                    Name = "User",
                    NormalizedName = "User".ToUpperInvariant()
                }
            };

            modelBuilder.Entity<IdentityRole>().HasData(list);
        }

    }
}
