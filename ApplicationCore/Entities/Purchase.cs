using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace ApplicationCore.Entities
{
    [Table("Purchase")]
    public class Purchase { 
    
        public int Id {  get; set; }
        public int UserId { get; set; }
        [MaxLength(450)]
        public string PurchaseNumber { get; set; }
        [Precision(18, 2)]
        public decimal TotalPrice { get; set; }
        public DateTime PurchaseDateTime { get; set; }
        public int MovieId { get; set; }
        public Movie Movie { get; set; }

    }
}
