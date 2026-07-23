using ApplicationCore.Contracts.Repositories;
using ApplicationCore.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class MovieRepository : Repository<Movie>, IMovieRespository
    {
        public MovieRepository(MovieShopDbContext dbContext) : base(dbContext)
        {
        }

        public IEnumerable<Movie> Get30HighestGrossingMovies()
        {
            var movies = _dbContext.Movies.OrderByDescending(x => x.Revenue).Take(30).ToList();
            return movies;
        }

        public IEnumerable<Movie> Get30HighestRatedMovies()
        {
            var movies = _dbContext.Movies.OrderByDescending(x => x.Rating).Take(30).ToList();
            return movies;
        }

        public override Movie GetById(int id)
        {
            var movie = _dbContext.Movies.Include(m => m.GenresOfMovie).ThenInclude(mg => mg.Genre).Include(m => m.Trailers)
                 .Include(m => m.CastsOfMovie).ThenInclude(m => m.Cast).FirstOrDefault(m => m.Id == id);

            if (movie == null) return null;
            movie.Rating = _dbContext.Reviews.Where(m => m.MovieId == id).Average(m=> m.Rating);
            return movie;
        }
    }
}
