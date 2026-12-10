using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class ProjekcijaConfiguration : IEntityTypeConfiguration<Projekcija>
    {
        public void Configure(EntityTypeBuilder<Projekcija> builder)
        {
            builder.ToTable("Projekcije", t =>
                t.HasCheckConstraint("CK_Projekcije_OsnovnaCena", "[OsnovnaCena] > 0"));

            builder.Property(p => p.OsnovnaCena)
                .HasPrecision(10, 2);

            builder.HasOne(p => p.Film)
                .WithMany(f => f.Projekcije)
                .HasForeignKey(p => p.FilmId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(p => p.Sala)
                .WithMany(s => s.Projekcije)
                .HasForeignKey(p => p.SalaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(p => new { p.SalaId, p.Pocetak });
        }
    }
}
