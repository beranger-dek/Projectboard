using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projectboard.Domain.Entities;

namespace Projectboard.Infrastructure.Data.Configurations
{
    public class CardConfiguration : IEntityTypeConfiguration<Card>
    {
        public void Configure(EntityTypeBuilder<Card> builder)
        {
            builder.HasKey(c => c.Id);
            builder.Property(c => c.Id).ValueGeneratedNever();
            builder.Property(c => c.Title).IsRequired().HasMaxLength(300);
            builder.Property(c => c.Description).HasMaxLength(4000);
            builder.Property(c => c.ColorId).IsRequired().HasMaxLength(50);
            builder.Property(c => c.Priority).HasConversion<string>().HasMaxLength(20);

            builder.Metadata.FindNavigation(nameof(Card.Assignments))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);
            builder.Metadata.FindNavigation(nameof(Card.Comments))!
                .SetPropertyAccessMode(PropertyAccessMode.Field);

            builder.HasMany(c => c.Assignments)
                .WithOne()
                .HasForeignKey(a => a.CardId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasMany(c => c.Comments)
                .WithOne()
                .HasForeignKey(cm => cm.CardId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}