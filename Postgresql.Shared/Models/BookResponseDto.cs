using System;
using System.Collections.Generic;
using System.Text;

namespace Postgresql.Shared.Models
{
    public class BookResponseDto
    {
        public int Id { get; init; }
        public string Title { get; init; }
        public string Author { get; init; }
        public string Description { get; init; }
        public DateTime PublishedDate { get; init; }
    }
}
