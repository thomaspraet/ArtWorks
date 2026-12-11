using ArtWorks.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace ArtWorks.DataAccess.Data
{
    public class ApplicationDbContext : IdentityDbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Technic> Technics { get; set; }
        public DbSet<Artist> Artists { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<Technic>().HasData(
                new Technic { Id = 1, Name = "Acryl" },
                new Technic { Id = 2, Name = "Aquarel" },
                new Technic { Id = 3, Name = "Aquarel & fineliner" },
                new Technic { Id = 4, Name = "Aquatint" },
                new Technic { Id = 5, Name = "Bister" },
                new Technic { Id = 6, Name = "Balpen & markers" },
                new Technic { Id = 7, Name = "Cement" },
                new Technic { Id = 8, Name = "Ets" },
                new Technic { Id = 9, Name = "Ets, droge naald" },
                new Technic { Id = 10, Name = "Gemengde techniek" },
                new Technic { Id = 11, Name = "Gouache" },
                new Technic { Id = 12, Name = "Houtsnede" },
                new Technic { Id = 13, Name = "Keramiek" },
                new Technic { Id = 14, Name = "Klei" },
                new Technic { Id = 15, Name = "Kleurpotlood" },
                new Technic { Id = 16, Name = "Linosnede" },
                new Technic { Id = 17, Name = "Nagellak" },
                new Technic { Id = 18, Name = "Litho" },
                new Technic { Id = 19, Name = "Offset druk" },
                new Technic { Id = 20, Name = "Olieverf" },
                new Technic { Id = 21, Name = "Oostindische inkt" },
                new Technic { Id = 22, Name = "Opgehoogde zeefdruk" },
                new Technic { Id = 23, Name = "PC grafiek" },
                new Technic { Id = 24, Name = "Print op doek" },
                new Technic { Id = 25, Name = "Print op fotopapier" },
                new Technic { Id = 26, Name = "Resin" },
                new Technic { Id = 27, Name = "Zeefdruk" }

            );
        }

    }
}
