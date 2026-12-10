using System.ComponentModel.DataAnnotations;

namespace homework_12.Models;

public class Article
{
    [Required]
    public int Id { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string Title { get; set; }
    
    [Required]
    public string Content { get; set; }
    
    [Required]
    [MaxLength(255)]
    public string Author { get; set; }
    
    [Required]
    public DateTime CreatedAt { get; set; } =  DateTime.Now;
    
    public DateTime? UpdatedAt { get; set; }
}