namespace Application.Dtos.Category;

public record CreateCategoryDto(string Name, string? Description);
public record UpdateCategoryDto(Guid Id, string Name, string? Description);
