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
        public DbSet<Product> Products { get; set; }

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
                new Artist { Id = 10, FirstName = "André", LastName = "Bruylandt", BirthPlace = "Onkerzele", BirthYear = 1944 },
                new Artist { Id = 11, FirstName = "Randall", LastName = "Casaer", BirthPlace = "Gent", BirthYear = 1967 },
                new Artist { Id = 12, FirstName = "Roland", LastName = "Cobbaut", BirthPlace = "", BirthYear = 0000 },
                new Artist { Id = 13, FirstName = "Claire", LastName = "Cocquyt", BirthPlace = "", BirthYear = 0000 },
                new Artist { Id = 14, FirstName = "Raf", LastName = "Coorevits", BirthPlace = "Sint-Niklaas", BirthYear = 1934 },
                new Artist { Id = 15, FirstName = "Tony", LastName = "De Bruycker", BirthPlace = "Gent", BirthYear = 1950 },
                new Artist { Id = 16, FirstName = "Vigdis", LastName = "De Cauter", BirthPlace = "Gent", BirthYear = 1974 },
                new Artist { Id = 17, FirstName = "Paul", LastName = "Decq", BirthPlace = "Wenduine", BirthYear = 1927 },
                new Artist { Id = 18, FirstName = "Jeanne", LastName = "De Dijn", BirthPlace = "Wichelen", BirthYear = 1919 },
                new Artist { Id = 19, FirstName = "Robert", LastName = "De keersmaecker", BirthPlace = "Bornem", BirthYear = 1955 },
                new Artist { Id = 20, FirstName = "Luc", LastName = "De Mot", BirthPlace = "Aalst", BirthYear = 1934 },
                new Artist { Id = 21, FirstName = "Pieter", LastName = "De Poortere", BirthPlace = "Gent", BirthYear = 1976 },
                new Artist { Id = 22, FirstName = "Gino", LastName = "Dermaut", BirthPlace = "Roeselare", BirthYear = 1951 },
                new Artist { Id = 23, FirstName = "Paul", LastName = "De Ryck", BirthPlace = "Aalst", BirthYear = 1953 },
                new Artist { Id = 24, FirstName = "Jozef", LastName = "De Schrijver", BirthPlace = "Aalst", BirthYear = 1916 },
                new Artist { Id = 25, FirstName = "François", LastName = "Deshommes", BirthPlace = "Aalst", BirthYear = 1939 },
                new Artist { Id = 26, FirstName = "Theo", LastName = "De Smedt", BirthPlace = "Aalst", BirthYear = 1938 },
                new Artist { Id = 27, FirstName = "Leen", LastName = "De Vos", BirthPlace = "Aalst", BirthYear = 1952 },
                new Artist { Id = 28, FirstName = "Frans", LastName = "De Vree", BirthPlace = "Aalst", BirthYear = 1934 },
                new Artist { Id = 29, FirstName = "Paul", LastName = "De Vylder", BirthPlace = "Sint-Niklaas", BirthYear = 1942 },
                new Artist { Id = 30, FirstName = "Ignace", LastName = "Dierickx", BirthPlace = "", BirthYear = 0000 },
                new Artist { Id = 31, FirstName = "Hans", LastName = "Droesbeke", BirthPlace = "Geraardsbergen", BirthYear = 1968 },
                new Artist { Id = 32, FirstName = "Ronald", LastName = "Ergo", BirthPlace = "Watervliet", BirthYear = 1936 },
                new Artist { Id = 33, FirstName = "", LastName = "Expha", BirthPlace = "Gent", BirthYear = 0000 },
                new Artist { Id = 34, FirstName = "Leonor", LastName = "Fini", BirthPlace = "Buenos Aires (ARG)", BirthYear = 1907 },
                new Artist { Id = 35, FirstName = "Rafaël", LastName = "Gorsen", BirthPlace = "Merksem", BirthYear = 1942 },
                new Artist { Id = 36, FirstName = "Daniël", LastName = "Hardyns", BirthPlace = "Gent", BirthYear = 1951 },
                new Artist { Id = 37, FirstName = "Henri", LastName = "Hemelsoet", BirthPlace = "Westdorpe (NL)", BirthYear = 1955 },
                new Artist { Id = 38, FirstName = "Eveline", LastName = "Henderickx", BirthPlace = "Aalst", BirthYear = 1931 },
                new Artist { Id = 39, FirstName = "Carla", LastName = "Heuvinck", BirthPlace = "", BirthYear = 0000 },
                new Artist { Id = 40, FirstName = "Luc", LastName = "Hoenraet", BirthPlace = "Aalst", BirthYear = 1941 },
                new Artist { Id = 41, FirstName = "Achiel", LastName = "Hutsebaut", BirthPlace = "Hofstade", BirthYear = 1936 },
                new Artist { Id = 42, FirstName = "Octave", LastName = "Landuyt", BirthPlace = "Gent", BirthYear = 1922 },
                new Artist { Id = 43, FirstName = "Fons", LastName = "Macharis", BirthPlace = "Denderbelle", BirthYear = 1927 },
                new Artist { Id = 44, FirstName = "Mik", LastName = "Maes", BirthPlace = "Aalst", BirthYear = 1959 },
                new Artist { Id = 45, FirstName = "", LastName = "MarieAnge", BirthPlace = "Nieuwpoort", BirthYear = 1963 },
                new Artist { Id = 46, FirstName = "Frans", LastName = "Minnaert", BirthPlace = "Idegem", BirthYear = 1929 },
                new Artist { Id = 47, FirstName = "Wilhelm", LastName = "Mechnig", BirthPlace = "Köln (GER)", BirthYear = 1929 },
                new Artist { Id = 48, FirstName = "Martina", LastName = "Mory", BirthPlace = "", BirthYear = 0000 },
                new Artist { Id = 49, FirstName = "Geert", LastName = "Opsomer", BirthPlace = "Waregem", BirthYear = 1958 },
                new Artist { Id = 50, FirstName = "Achiel", LastName = "Pauwels", BirthPlace = "Mariakerke", BirthYear = 1932 },
                new Artist { Id = 51, FirstName = "Dany", LastName = "Persoons", BirthPlace = "Aspelare", BirthYear= 1938 },
                new Artist { Id = 52, FirstName = "Cyriel", LastName = "Poep", BirthPlace = "Lede", BirthYear = 1870 },
                new Artist { Id = 53, FirstName = "Brigitta", LastName = "Praet", BirthPlace = "Wichelen", BirthYear = 1959 },
                new Artist { Id = 54, FirstName = "Matteas", LastName = "Praet", BirthPlace = "Aalst", BirthYear = 1988 },
                new Artist { Id = 55, FirstName = "Paul", LastName = "Ryckaert", BirthPlace = "Waarschoot", BirthYear = 1951 },
                new Artist { Id = 56, FirstName = "André", LastName = "Roelant", BirthPlace = "Sint-Niklaas", BirthYear = 1942 },
                new Artist { Id = 57, FirstName = "Walter", LastName = "Schelfhout", BirthPlace = "Aalst", BirthYear = 1942 },
                new Artist { Id = 58, FirstName = "Guy", LastName = "Smet", BirthPlace = "Dendermonde", BirthYear = 1954 },
                new Artist { Id = 59, FirstName = "Jeroom", LastName = "Snelders", BirthPlace = "Borgerhout", BirthYear = 1977 },
                new Artist { Id = 60, FirstName = "Paul", LastName = "Van den Abeele", BirthPlace = "Aalst", BirthYear = 1929 },
                new Artist { Id = 61, FirstName = "Guy", LastName = "Van den Eeckhaut", BirthPlace = "Aalst", BirthYear = 1949 },
                new Artist { Id = 62, FirstName = "Jan", LastName = "Van Der Aa", BirthPlace = "Hemiksem", BirthYear = 1927 },
                new Artist { Id = 63, FirstName = "Jean-Paul", LastName = "van der Poorten", BirthPlace = "Aalst", BirthYear = 1951 },
                new Artist { Id = 64, FirstName = "Rika", LastName = "Van Dyke", BirthPlace = "Brugge", BirthYear = 1948 },
                new Artist { Id = 65, FirstName = "Tom", LastName = "Verhoeven", BirthPlace = "Wetteren", BirthYear = 1979 },
                new Artist { Id = 66, FirstName = "Roger", LastName = "Wittewrongel", BirthPlace = "Blankenberge", BirthYear = 1933 },
                new Artist { Id = 67, FirstName = "Kimiko", LastName = "Yoshida", BirthPlace = "Tokyo (JAP)", BirthYear = 1963 },
                new Artist { Id = 68, FirstName = "Jacky", LastName = "Zegers", BirthPlace = "", BirthYear = 0000 }


            );

            builder.Entity<Product>().HasData(
                new Product
                {
                    Id = 1,
                    Title = "geen titel",
                    Dimensions = "90 x 65",
                    ArtistId = 1,
                    TechnicId = 2,
                    ImageUrl = "~/images/products/NBAIL001.png"
                },

                new Product
                {
                    Id = 2,
                    Title = "De avond",
                    Dimensions = "198x220",
                    ArtistId = 4,
                    TechnicId = 16,
                    ImageUrl = "~/images/products/EBAU002.png"


                },

                new Product
                {
                    Id = 3,
                    Title = "Niets is definitief behalve de dood",
                    Dimensions = "245x320",
                    ArtistId = 4,
                    TechnicId = 16,
                    ImageUrl = "~/images/products/EBAU001.png"

                },

                new Product
                {
                    Id = 4,
                    Title = "Dromen zijn de vleugels van de nacht",
                    Dimensions = "200x215",
                    ArtistId = 4,
                    TechnicId = 16,
                    ImageUrl = "~/images/products/EBAU003.png"

                },

                new Product
                {
                    Id = 5,
                    Title = "Geisha Hoerke",
                    Dimensions = "240x210",
                    ArtistId = 21,
                    TechnicId = 12,
                    ImageUrl = "~/images/products/PDP001.png"

                },

                new Product
                {
                    Id = 6,
                    Title = "De zeven leeftijden van de mens",
                    Dimensions = "200x195",
                    ArtistId = 9,
                    TechnicId = 27,
                    ImageUrl = "~/images/products/PBRU001.png"

                },

                new Product
                {
                    Id = 7,
                    Title = "geen titel",
                    Dimensions = "297x210",
                    ArtistId = 7,
                    TechnicId = 2,
                    ImageUrl = "~/images/products/ABER002.png"

                }

                );
        }
    }
}
