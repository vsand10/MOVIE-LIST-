using System;
using Microsoft.EntityFrameworkCore;

namespace MovieList.Models
{
	public class MovieContext : DbContext

	{
		public MovieContext(DbContextOptions<MovieContext> options)
			:base(options) { }
		

        public DbSet<Movie> Movies { get; set; } = null!;
        public DbSet<Genre> Genres { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);


            modelBuilder.Entity<Movie>().HasData(
                new Movie
                {
                    MovieId = 1,
                    GenreId = "D",
                    Name = "Casablanca",
                    Year = 1943,
                    Rating = 5

                },
                new Movie
                {
                    MovieId = 2,
                    GenreId = "A",
                    Name = "Wonder Woman",
                    Year = 2017,
                    Rating = 3

                },
                new Movie
                {
                    MovieId = 3,
                    GenreId = "R",
                    Name = "Moonstruck",
                    Year = 1988,
                    Rating = 4

                }
            );

            modelBuilder.Entity<Genre>().HasData(
                new Genre { GenreId = "A", Name = "Action" },
                new Genre { GenreId = "C", Name = "Comedy" },
                new Genre { GenreId = "D", Name = "Drama" },
                new Genre { GenreId = "H", Name = "Horror" },
                new Genre { GenreId = "M", Name = "Musical" },
                new Genre { GenreId = "R", Name = "RomCom" },
                new Genre { GenreId = "S", Name = "SciFi" }
            );



            
        }
    }

}


