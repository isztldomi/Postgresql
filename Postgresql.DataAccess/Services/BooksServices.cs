using Microsoft.EntityFrameworkCore;
using Postgresql.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Postgresql.DataAccess.Services
{
    internal class BooksServices : IBooksServices
    {
        private readonly PostgresqlDbContext _context;
        public BooksServices(PostgresqlDbContext context)
        {
            _context = context;
        }

        public async Task<IReadOnlyCollection<Book>> GetBooksAsync()
        {
            return await _context.Books.ToListAsync();
        }
        public async Task<Book> GetBookByIdAsync(int id)
        {
            return await _context.Books.FirstOrDefaultAsync(b => b.Id == id);
        }
    }
}
