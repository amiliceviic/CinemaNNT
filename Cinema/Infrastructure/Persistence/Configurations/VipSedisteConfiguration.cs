using Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Persistence.Configurations
{
    public class VipSedisteConfiguration : IEntityTypeConfiguration<VipSediste>
    {
        public void Configure(EntityTypeBuilder<VipSediste> builder)
        {
            builder.Property(v => v.Doplata)
                .HasPrecision(10, 2);
        }
    }
}
