using System.ComponentModel.DataAnnotations;

namespace homework_12.DTOs;

public record ArticleUpdateDto(
    [Required]
    [Range(1, int.MaxValue, ErrorMessage = "Invalid article Id")]
    int Id,
    
    [Required]
    [MaxLength(255)]
    string Title,
        
    [Required]
    string Content,
        
    [Required]
    [MaxLength(255)]
    string Author
);