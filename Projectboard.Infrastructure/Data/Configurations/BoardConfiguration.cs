using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projectboard.Domain.Entities;

namespace Projectboard.Infrastructure.Data.Configurations
{
    public class BoardConfiguration : IEntityTypeConfiguration<Board>
    {
        public void Configure(EntityTypeBuilder<Board> builder)
        {
            builder.HasKey(b => b.Id);
            builder.Property(b => b.Id).ValueGeneratedNever();
            builder.Property(b => b.Name).IsRequired().HasMaxLength(200);

            builder.Metadata.FindNavigation(nameof(Board.Columns))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
            builder.Metadata.FindNavigation(nameof(Board.Activity))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
            builder.Metadata.FindNavigation(nameof(Board.Members))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany(b => b.Columns)
                .WithOne()
                .HasForeignKey(c => c.BoardId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(b => b.Activity)
                .WithOne()
                .HasForeignKey(a => a.BoardId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(b => b.Members)
                .WithOne()
                .HasForeignKey(m => m.BoardId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}