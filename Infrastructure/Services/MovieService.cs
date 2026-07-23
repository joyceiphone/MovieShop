using ApplicationCore.Contracts.Repositories;
using ApplicationCore.Contracts.Services;
using ApplicationCore.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Services
{
    public class MovieService:IMovieService
    {
        private readonly IMovieRespository _movieRespository;
        public MovieService(IMovieRespository movieRespository)
        {
            _movieRespository = movieRespository;
        }

        public List<MovieCard> Get30HighestGrossingMovies()
        {
            var movies = _movieRespository.Get30HighestGrossingMovies();
            var movieCards = new List<MovieCard>();
            foreach(var movie in movies)
            {
                movieCards.Add(new MovieCard { Id = movie.Id, Title = movie.Title, 
                PosterUrl = movie.PosterUrl});
            }

            return movieCards;
        }

        public MovieDetailModel GetMovieDetails(int id) { 
            var movie = _movieRespository.GetById(id);
            if(movie == null)
            {
                return null;
            }

            var movieDetails = new MovieDetailModel
            {
                Id = movie.Id,
                Title = movie.Title,
                Overview = movie.Overview,
                Tagline = movie.Tagline,
                Budget = movie.Budget,
                Revenue = movie.Revenue,
                ImdbUrl = movie.ImdbUrl,
                TmdbUrl = movie.TmdbUrl,
                PosterUrl = movie.PosterUrl,
                BackdropUrl = movie.BackdropUrl,
                OriginalLanguage = movie.OriginalLanguage,
                ReleaseDate = movie.ReleaseDate,
                RunTime = movie.RunTime,
                Price = movie.Price,
                Rating = movie.Rating
            };

            movieDetails.Trailers = new List<TrailerModel>();
            foreach(var trailer in movie?.Trailers)
            {
                movieDetails.Trailers.Add(new TrailerModel
                {
                    Id = trailer.Id,
                    Name = trailer.Name,
                    TrailerUrl = trailer.TrailerUrl,
                });
            }
            movieDetails.Genres = new List<GenreModel>();
            foreach(var genre in movie.GenresOfMovie)
            {
                movieDetails.Genres.Add(new GenreModel
                {
                    Id = genre.GenreId,
                    Name = genre.Genre.Name,
                });
            }
            movieDetails.Casts = new List<CastModel>();
            foreach(var cast in movie.CastsOfMovie)
            {
                movieDetails.Casts.Add(new CastModel
                {
                    Id = cast.CastId,
                    Name = cast.Cast.Name,
                    ProfilePath = cast.Cast.ProfilePath,
                    Character = cast.Character,
                });
            }
            return movieDetails;
        }
    }
}
