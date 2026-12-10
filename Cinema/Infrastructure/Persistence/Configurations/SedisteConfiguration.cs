using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class SedisteConfiguration : IEntityTypeConfiguration<Sediste>
    {
        public void Configure(EntityTypeBuilder<Sediste> builder)
        {
            builder.ToTable("Sedista", t =>
                t.HasCheckConstraint("CK_Sedista_RedBroj", "[Red] > 0 AND [Broj] > 0"));

            builder.HasDiscriminator<string>("Tip")
                .HasValue<StandardnoSediste>("Standardno")
                .HasValue<VipSediste>("VIP");

            builder.Property<string>("Tip")
                .HasMaxLength(20)
                .IsRequired();

            builder.HasOne(s => s.Sala)
                .WithMany(s => s.Sedista)
                .HasForeignKey(s => s.SalaId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(s => new { s.SalaId, s.Red, s.Broj })
                .IsUnique();
        }
    }
}
