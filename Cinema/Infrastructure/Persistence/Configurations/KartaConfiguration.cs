using Domain;
using Infrastructure.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class KartaConfiguration : IEntityTypeConfiguration<Karta>
    {
        public void Configure(EntityTypeBuilder<Karta> builder)
        {
            builder.ToTable("Karte", t =>
                t.HasCheckConstraint("CK_Karte_Cena", "[Cena] > 0"));

            builder.Property(k => k.Cena)
                .HasPrecision(10, 2);

            builder.HasOne(k => k.Projekcija)
                .WithMany(p => p.Karte)
                .HasForeignKey(k => k.ProjekcijaId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne(k => k.Sediste)
                .WithMany()
                .HasForeignKey(k => k.SedisteId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasOne<ApplicationUser>()
                .WithMany()
                .HasForeignKey(k => k.KupacId)
                .IsRequired()
                .OnDelete(DeleteBehavior.Restrict);

            builder.HasIndex(k => new { k.ProjekcijaId, k.SedisteId })
                .IsUnique()
                .HasDatabaseName("UX_Karte_ProjekcijaId_SedisteId");
        }
    }
}
