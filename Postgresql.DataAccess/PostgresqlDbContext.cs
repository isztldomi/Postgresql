using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Postgresql.DataAccess.Models;

namespace Postgresql.DataAccess
{
    public class PostgresqlDbContext : DbContext
    {
        public DbSet<Book> Books { get; set; }

        public PostgresqlDbContext(DbContextOptions<PostgresqlDbContext> options) : base(options)
        {
        }
    }
}
