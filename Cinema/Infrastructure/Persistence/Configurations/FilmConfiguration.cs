using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class FilmConfiguration : IEntityTypeConfiguration<Film>
    {
        public void Configure(EntityTypeBuilder<Film> builder)
        {
            builder.ToTable("Filmovi", t =>
                t.HasCheckConstraint("CK_Filmovi_TrajanjeMinuta", "[TrajanjeMinuta] > 0"));

            builder.Property(f => f.Naziv)
                .IsRequired()
                .HasMaxLength(200);

            builder.Property(f => f.Opis)
                .HasMaxLength(2000);
        }
    }
}
