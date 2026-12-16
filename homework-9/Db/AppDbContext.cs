using homework_9.Models;
using Microsoft.EntityFrameworkCore;

namespace homework_9.Db;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData( 
            new Book(){ Id=1, Name="Clean Code", Author="Robert Martin"},
            new Book(){ Id=2, Name="1984", Author="George Orwell"},
            new Book(){ Id=3, Name="Pride and Prejudice", Author="Jane Austen"}
        );
        
    }
}