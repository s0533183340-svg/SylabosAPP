using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using System;
using Entities;

namespace DAL
{
    public class LibraryContext : DbContext
    {
        public DbSet<Category> Categories { get; set; }
        public DbSet<Book> Books { get; set; }
        public DbSet<Chapter> Chapters { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=LibraryDB;Integrated Security=True;Connect Timeout=30;Encrypt=False;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False");
            }
          
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Book>()
                .HasOne(b=>b.Category)
                .WithMany(c=>c.Books)
                .HasForeignKey(b=>b.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 4, CategoryName = "עיון", FloorNumber = 1 },
                new Category { Id = 5, CategoryName = "סיפורת", FloorNumber = 2 }
            );

            modelBuilder.Entity<Book>().HasData(
                new Book { BookId = 4, Title = "אל תחטאו בילד", Author = "הרב יעקובזון", PageCount = 200, CategoryId = 4 },
                new Book { BookId = 5, Title = "שלום בית לשלמות הבית", Author = "מחבר ב", PageCount = 150, CategoryId = 5 }
            );
        }
    }
}



        
    
