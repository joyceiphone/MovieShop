using ApplicationCore.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace ApplicationCore.Contracts.Repositories
{
    public interface IMovieRespository:IRepository<Movie>
    {
        IEnumerable<Movie> Get30HighestGrossingMovies();
        IEnumerable<Movie> Get30HighestRatedMovies();
    }
}
