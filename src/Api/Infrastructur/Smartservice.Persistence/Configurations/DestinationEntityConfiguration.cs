using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartService.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartService.Persistence.Configurations
{
    public class DestinationEntityConfiguration : IEntityTypeConfiguration<Destination> 
    {
        public void Configure(EntityTypeBuilder<Destination> builder)
        {
            builder.ToTable("Destinations", SmartServiceContext.DEFAULT_SCHEMA);
            builder.HasKey(d => d.Id);
            builder.Property(d => d.Name).IsRequired().HasMaxLength(100);
            builder.HasIndex(d => d.Name).IsUnique();
            builder.Property(d => d.BaseUrl).IsRequired().HasMaxLength(400);
            builder.Property(d => d.IsEnabled).HasDefaultValue(true);
            builder.Property(d => d.Note).HasMaxLength(400);
            builder.Property(d => d.CreatedAt).HasColumnType("datetimeoffset(3)").IsRequired();
            builder.Property(d => d.UpdatedAt).HasColumnType("datetimeoffset(3)");
            builder.Property(d => d.RowVersion).IsRowVersion();
        }
    }
}
