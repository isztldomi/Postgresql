using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Postgresql.DataAccess.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Postgresql.DataAccess
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration config)
        {
            var connectionString = config.GetConnectionString("DefaultConnection");
            
            services.AddDbContext<PostgresqlDbContext>(options =>
                options.UseNpgsql(connectionString));

            services.AddScoped<IBooksServices, BooksServices>();

            return services;
        }
    }
}
