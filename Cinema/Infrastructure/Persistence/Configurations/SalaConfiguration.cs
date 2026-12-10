using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class SalaConfiguration : IEntityTypeConfiguration<Sala>
    {
        public void Configure(EntityTypeBuilder<Sala> builder)
        {
            builder.ToTable("Sale");

            builder.Property(s => s.Naziv)
                .IsRequired()
                .HasMaxLength(50);

            builder.HasIndex(s => s.Naziv)
                .IsUnique();
        }
    }
}
