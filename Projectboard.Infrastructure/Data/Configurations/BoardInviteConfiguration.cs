using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projectboard.Domain.Entities;

namespace Projectboard.Infrastructure.Data.Configurations
{
    public class BoardInviteConfiguration : IEntityTypeConfiguration<BoardInvite>
    {
        public void Configure(EntityTypeBuilder<BoardInvite> builder)
        {
            builder.HasKey(i => i.Id);
            builder.Property(i => i.Id).ValueGeneratedNever();
            builder.Property(i => i.Status).HasConversion<string>().HasMaxLength(20);
        }
    }
}