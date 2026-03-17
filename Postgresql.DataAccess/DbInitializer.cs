using Microsoft.EntityFrameworkCore;
using Postgresql.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Postgresql.DataAccess
{
    public static class DbInitializer
    {
        public static void Initialize(PostgresqlDbContext context)
        {
            // Lefuttatja a migrációkat (létrehozza az adatbázist, ha nincs)
            context.Database.Migrate();

            // Ha már van adat, nem seedelünk újra
            if (context.Books.Any())
            {
                return;
            }

            // Kezdő adatok
            var books = new Book[]
            {
                new Book
                {
                    Title = "Clean Code",
                    Author = "Robert C. Martin",
                    Description = "A handbook of agile software craftsmanship.",
                    PublishedDate = DateTime.SpecifyKind(new DateTime(2008, 8, 1), DateTimeKind.Utc)
                },
                new Book
                {
                    Title = "The Pragmatic Programmer",
                    Author = "Andrew Hunt, David Thomas",
                    Description = "Journey to mastery for modern developers.",
                    PublishedDate = DateTime.SpecifyKind(new DateTime(1999, 10, 30), DateTimeKind.Utc)
                },
                new Book
                {
                    Title = "Design Patterns",
                    Author = "Erich Gamma et al.",
                    Description = "Elements of reusable object-oriented software.",
                    PublishedDate = DateTime.SpecifyKind(new DateTime(1994, 10, 21), DateTimeKind.Utc)
                }
            };

            context.Books.AddRange(books);
            context.SaveChanges();
        }

    }
}
