using Library_EF.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_EF
{
    public class LibraryContext : DbContext
    {
        public DbSet<Author> Authors { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Genre> Genres { get; set; }


        public LibraryContext(DbContextOptions<LibraryContext> options) : base(options) {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Author>().HasKey(k => k.Id);
            modelBuilder.Entity<Author>().Property(n => n.Name).IsRequired().HasMaxLength(30).HasColumnType("varchar(30)");
            modelBuilder.Entity<Author>().HasMany(b => b.Books).WithOne(a => a.Author).HasForeignKey(f => f.AuthorId);

            modelBuilder.Entity<Genre>().HasKey(k => k.Id);
            modelBuilder.Entity<Genre>().Property(n => n.Name).IsRequired().HasMaxLength(30).HasColumnType("varchar(30)");
            modelBuilder.Entity<Genre>().HasMany(b => b.Books).WithOne(g => g.Genre).HasForeignKey(f => f.GenreId);

            modelBuilder.Entity<Book>().HasKey(K => K.Id);
            modelBuilder.Entity<Book>().Property(n => n.Name).IsRequired().HasMaxLength(30).HasColumnType("varchar(30)");
            modelBuilder.Entity<Book>().Property(n => n.Title).IsRequired().HasMaxLength(30).HasColumnType("varchar(30)");
        }

        /*protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
          *//*  if (!optionsBuilder.IsConfigured) 
            {
                optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=MyDb;Username=postgres;Password=mypassword");
            }*//*
        }*/
    }
}
