using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projectboard.Domain.Entities;

namespace Projectboard.Infrastructure.Data.Configurations
{
    public class ActivityEntryConfiguration : IEntityTypeConfiguration<ActivityEntry>
    {
        public void Configure(EntityTypeBuilder<ActivityEntry> builder)
        {
            builder.HasKey(a => a.Id);
            builder.Property(a => a.Id).ValueGeneratedNever();
            builder.Property(a => a.Message).IsRequired().HasMaxLength(500);
            builder.Property(a => a.AuthorName).IsRequired().HasMaxLength(200);
        }
    }
}