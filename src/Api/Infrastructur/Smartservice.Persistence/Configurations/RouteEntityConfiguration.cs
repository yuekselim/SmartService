using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartService.Domain.Entities;

namespace SmartService.Persistence.Configurations
{
    public class RouteEntityConfiguration : IEntityTypeConfiguration<Route>
    {
        public void Configure(EntityTypeBuilder<Route> builder)
        {
            builder.ToTable("Routes", SmartServiceContext.DEFAULT_SCHEMA);
            builder.HasKey(r => r.Id);
            builder.Property(r => r.DestinationId).IsRequired();
            builder.Property(r => r.PathPattern).IsRequired().HasMaxLength(200);
            builder.Property(r => r.HttpMethods).IsRequired().HasMaxLength(100);
            builder.Property(r => r.IsEnabled).HasDefaultValue(true);
            builder.Property(r => r.OrderNo).IsRequired();
            builder.Property(r => r.CreatedAt).HasColumnType("datetimeoffset(3)").IsRequired();
            builder.Property(r => r.UpdatedAt).HasColumnType("datetimeoffset(3)");
           builder.HasOne<Destination>()
                  .WithMany()
                  .HasForeignKey(r => r.DestinationId)
                  .OnDelete(DeleteBehavior.Cascade);
            builder.HasIndex(r => new { r.DestinationId, r.PathPattern }).IsUnique();
            builder.HasIndex(r => new { r.DestinationId, r.OrderNo });
        }
    }
}
