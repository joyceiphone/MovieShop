using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace ApplicationCore.Entities
{
    public class Review
    {
        public int MovieId { get; set; }
        public int UserId { get; set; }
        [Precision(3, 2)]
        public decimal Rating { get; set; }

        public string? ReviewText { get; set;  }
        public Movie Movie { get; set; }
        public User User { get; set; }
    }
}
