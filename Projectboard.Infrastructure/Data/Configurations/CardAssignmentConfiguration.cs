using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Projectboard.Domain.Entities;

namespace Projectboard.Infrastructure.Data.Configurations
{
    public class CardAssignmentConfiguration : IEntityTypeConfiguration<CardAssignment>
    {
        public void Configure(EntityTypeBuilder<CardAssignment> builder)
        {
            builder.HasKey(a => new { a.CardId, a.UserId });
        }
    }
}