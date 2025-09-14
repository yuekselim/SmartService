using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SmartService.Domain.Entities;

namespace SmartService.Persistence.Configurations
{
    public class RequestLogEntityConfiguration : IEntityTypeConfiguration<RequestLog>
    {
        public void Configure(EntityTypeBuilder<RequestLog> builder)
        {
           builder.ToTable("RequestLogs", SmartServiceContext.DEFAULT_SCHEMA);
            builder.HasKey(rl => rl.Id);
            builder.Property(rl => rl.Id).ValueGeneratedOnAdd();
            builder.Property(rl => rl.DestinationId).IsRequired();
            builder.Property(rl => rl.Method).IsRequired().HasMaxLength(10);
            builder.Property(rl => rl.RequestPath).IsRequired().HasMaxLength(400);
            builder.Property(rl => rl.CorrelationId).IsRequired().HasMaxLength(64);
            builder.Property(rl => rl.CreatedAt).HasColumnType("datetimeoffset(3)").IsRequired();
            builder.Property(rl => rl.StatusCode).IsRequired();
            builder.Property(rl => rl.LatencyMs).IsRequired();
            builder.Property(rl => rl.UserName).HasMaxLength(100);
            builder.HasOne<Destination>()
                   .WithMany()
                   .HasForeignKey(rl => rl.DestinationId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.HasIndex(rl =>  new { rl.DestinationId , rl.CreatedAt});
            builder.HasIndex(rl => new { rl.CreatedAt  });
        }
    }
}

