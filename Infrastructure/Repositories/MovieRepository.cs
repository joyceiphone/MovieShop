using ApplicationCore.Contracts.Repositories;
using ApplicationCore.Entities;
using ApplicationCore.Models;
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

        public async Task<IEnumerable<Movie>> Get30HighestGrossingMovies()
        {
            var movies = await _dbContext.Movies.OrderByDescending(x => x.Revenue).Take(30).ToListAsync();
            return movies;
        }

        public async Task<IEnumerable<Movie>> Get30HighestRatedMovies()
        {
            var movies = await _dbContext.Movies.OrderByDescending(x => x.Rating).Take(30).ToListAsync();
            return movies;
        }

        public override async Task<Movie> GetById(int id)
        {
            var movie = await _dbContext.Movies.Include(m => m.GenresOfMovie).ThenInclude(mg => mg.Genre).Include(m => m.Trailers)
                 .Include(m => m.CastsOfMovie).ThenInclude(m => m.Cast).FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null) return null;
            movie.Rating = await _dbContext.Reviews.Where(m => m.MovieId == id).AverageAsync(m=> m.Rating);
            return movie;
        }

        public async Task<PagedResultSet<Movie>> GetMoviesByGenre(int genreId, int pageSize = 30, int pageNumber = 1)
        {
            var totalCount = await _dbContext.MovieGenres.Where(m => m.GenreId == genreId).CountAsync();
            if(totalCount == 0)
            {
                throw new Exception("No Movies Found for that genre");
            }
            var movies = await _dbContext.MovieGenres
                .Where(m => m.GenreId == genreId)
                .Include(m => m.Movie)
                .OrderBy(m => m.MovieId)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Select(m=> m.Movie)
                .ToListAsync();
            PagedResultSet<Movie> pagedMovies = new PagedResultSet<Movie>(movies, pageNumber, pageSize, totalCount);
            return pagedMovies;
        }
    }
}
