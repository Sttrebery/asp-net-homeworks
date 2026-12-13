using homework_9.Models;
using Microsoft.EntityFrameworkCore;

namespace homework_9.Db;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Book> Books { get; set; } = null!;
    public DbSet<Forecast> Forecasts { get; set; } = null!;
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Book>().HasData( 
            new Book(){ Id=1, Name="Clean Code", Author="Robert Martin"},
            new Book(){ Id=2, Name="1984", Author="George Orwell"},
            new Book(){ Id=3, Name="Pride and Prejudice", Author="Jane Austen"}
        );
        
        modelBuilder.Entity<Forecast>().HasData(
            new Forecast { Id=1, City = "Moscow", Temperature = -5.2, WindSpeed = 4.5, Description = "Облачно, небольшой снег" },
            new Forecast { Id=2, City = "London", Temperature = 8.4, WindSpeed = 6.1, Description = "Пасмурно, морось" },
            new Forecast { Id=3, City = "Tokyo", Temperature = 14.0, WindSpeed = 3.2, Description = "Ясно" }
        );
    }
}