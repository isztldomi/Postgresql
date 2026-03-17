using Postgresql.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Postgresql.DataAccess.Services
{
    public interface IBooksServices
    {
        Task<IReadOnlyCollection<Book>> GetBooksAsync();
        Task<Book> GetBookByIdAsync(int id);
    }
}
