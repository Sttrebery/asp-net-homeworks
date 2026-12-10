using homework_12.Models;
using Microsoft.EntityFrameworkCore;

namespace homework_12.Db;

public class AppDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<Article> Articles { get; set; }
    
}