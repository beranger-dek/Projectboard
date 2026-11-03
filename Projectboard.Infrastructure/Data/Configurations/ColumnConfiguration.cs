using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projectboard.Domain.Entities;

namespace Projectboard.Infrastructure.Data.Configurations
{
    public class ColumnConfiguration : IEntityTypeConfiguration<Column>
    {
        public void Configure(EntityTypeBuilder<Column> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedNever();
            builder.Property(c => c.Title).IsRequired().HasMaxLength(100);

            builder.Metadata.FindNavigation(nameof(Column.Cards))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany(c => c.Cards)
                .WithOne()
                .HasForeignKey(c => c.ColumnId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}