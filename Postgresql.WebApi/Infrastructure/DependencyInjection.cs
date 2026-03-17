using AutoMapper;

namespace Postgresql.WebApi.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddAutomapper(this IServiceCollection services)
        {
            // 16.x helyes forma: Action<IMapperConfigurationExpression> lambda
            services.AddAutoMapper(cfg => cfg.AddProfile<MappingProfile>());

            return services;
        }

    }
}
