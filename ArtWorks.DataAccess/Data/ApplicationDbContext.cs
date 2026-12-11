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

            builder.Entity<Artist>().HasData(
                new Artist { Id = 1, FirstName = "Nancy", LastName = "Bailleux", BirthPlace = "Antwerpen", BirthYear = 1964 },
                new Artist { Id = 2, LastName = "Banksy", BirthPlace = "Yate (UK)", BirthYear = 1974 },
                new Artist { Id = 3, FirstName = "Gerrit", LastName = "Baten", BirthPlace = "Aalst", BirthYear = 1959 },
                new Artist { Id = 4, FirstName = "Etienne", LastName = "Bauwens", BirthPlace = "Aalst", BirthYear = 1930 },
                new Artist { Id = 5, FirstName = "Geert", LastName = "Bauwens", BirthPlace = "Aalst", BirthYear = 1961 },
                new Artist { Id = 6, FirstName = "René", LastName = "Bekaert", BirthPlace = "Aalst", BirthYear = 1938 },
                new Artist { Id = 7, FirstName = "André", LastName = "Berner", BirthPlace = "Vilvoorde", BirthYear = 1955 },
                new Artist { Id = 8, FirstName = "Walter", LastName = "Brems", BirthPlace = "Reet", BirthYear = 1947 },
                new Artist { Id = 9, FirstName = "Pedro", LastName = "Brugada", BirthPlace = "Girona (ESP)", BirthYear = 1952 },
                new Artist { Id = 10, FirstName = "André", LastName = "Bruylandt", BirthPlace = "Onkerzele", BirthYear = 1944 }

            );
        }

    }
}
