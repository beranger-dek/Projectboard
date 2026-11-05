using Microsoft.EntityFrameworkCore;
using Projectboard.Domain.Entities;

namespace Projectboard.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Board> Boards => Set<Board>();
        public DbSet<Column> Columns => Set<Column>();
        public DbSet<Card> Cards => Set<Card>();
        public DbSet<CardAssignment> CardAssignments => Set<CardAssignment>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<ActivityEntry> ActivityEntries => Set<ActivityEntry>();
        public DbSet<BoardMember> BoardMembers => Set<BoardMember>();
        public DbSet<BoardInvite> BoardInvites => Set<BoardInvite>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        }
    }
}