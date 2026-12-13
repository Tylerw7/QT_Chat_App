using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ChatServer.Models;


namespace ChatServer.Data
{
    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<User> Users => Set<User>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Turn on the citext extension for this database.
            // Must come before any column uses the citext type.
            modelBuilder.HasPostgresExtension("citext");

            // No two users can have the same username.
            modelBuilder.Entity<User>()
                .HasIndex(u => u.Username)
                .IsUnique();

            // Case-insensitive column: "Alice" and "alice" count as the same username.
            modelBuilder.Entity<User>()
                .Property(u => u.Username)
                .HasColumnType("citext");
        }
    }
}