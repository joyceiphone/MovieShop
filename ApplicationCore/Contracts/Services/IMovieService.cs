using ApplicationCore.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationCore.Contracts.Services
{
    public interface IMovieService
    {
        List<MovieCard> Get30HighestGrossingMovies();
        MovieDetailModel GetMovieDetails(int id);
    }
}
