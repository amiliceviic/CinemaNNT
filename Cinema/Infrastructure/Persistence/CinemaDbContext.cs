using Domain;
using Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence
{
    public class CinemaDbContext: IdentityDbContext<ApplicationUser>
    {
        public CinemaDbContext(DbContextOptions<CinemaDbContext> options) : base(options)
        {
        }

        public DbSet<Film> Filmovi => Set<Film>();
        public DbSet<Sala> Sale => Set<Sala>();
        public DbSet<Sediste> Sedista => Set<Sediste>();
        public DbSet<Projekcija> Projekcije => Set<Projekcija>();
        public DbSet<Karta> Karte => Set<Karta>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(CinemaDbContext).Assembly);
        }
    }
}
