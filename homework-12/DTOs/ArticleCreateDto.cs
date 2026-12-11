using System.ComponentModel.DataAnnotations;

namespace homework_12.DTOs;

public record ArticleCreateDto(
    [Required]
    [MaxLength(255)]
    string Title,
        
    [Required]
    string Content,
        
    [Required]
    [MaxLength(255)]
    string Author
);