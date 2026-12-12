using homework_12.DTOs;

namespace homework_12.ViewModels;

public record ArticleIndexViewModel(List<ArticleDto> Articles, string? Author);