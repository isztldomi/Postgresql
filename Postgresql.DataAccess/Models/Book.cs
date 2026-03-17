using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Postgresql.DataAccess.Models
{
    public class Book
    {
        [Key]
        public int Id { get; set; }
        [MaxLength(50)]
        public required string Title { get; set; }
        [MaxLength(50)]
        public required string Author { get; set; }
        [MaxLength(500)]
        public required string Description { get; set; }
        public required DateTime PublishedDate { get; set; }
    }
}
