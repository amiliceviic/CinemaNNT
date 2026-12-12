using Application.Abstractions;
using Infrastructure.Identity;
using Infrastructure.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Persistence.Citanje;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = configuration.GetConnectionString("Bioskop")
                ?? throw new InvalidOperationException("Nedostaje connection string 'Bioskop' u appsettings.json.");

            services.AddDbContext<CinemaDbContext>(options => options
                .UseSqlServer(connectionString)
                .UseSeeding((context, _) => DbSeeder.Seed((CinemaDbContext)context))
                .UseAsyncSeeding((context, _, ct) => DbSeeder.SeedAsync((CinemaDbContext)context, ct)));

            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<IProjekcijaCitanje, ProjekcijaCitanje>();

            services.AddIdentityCore<ApplicationUser>(options =>
            {
                options.User.RequireUniqueEmail = true;
                options.Password.RequiredLength = 8;
            })
                .AddRoles<IdentityRole>()
                .AddEntityFrameworkStores<CinemaDbContext>();

            services.AddScoped<IIdentityService, IdentityService>();

            return services;
        }
    }
}
