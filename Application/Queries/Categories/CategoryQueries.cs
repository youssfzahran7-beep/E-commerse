using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Queries.Categories;

public record GetAllCategoriesQuery : IRequest<List<Category>>;
public class GetAllCategoriesQueryHandler : IRequestHandler<GetAllCategoriesQuery, List<Category>>
{
    private readonly IApplicationDbContext _context;
    public GetAllCategoriesQueryHandler(IApplicationDbContext context) => _context = context;
    public async Task<List<Category>> Handle(GetAllCategoriesQuery request, CancellationToken cancellationToken) =>
        await _context.Categories.AsNoTracking().ToListAsync(cancellationToken);
}

public record GetCategoryByIdQuery(Guid Id) : IRequest<Category?>;
public class GetCategoryByIdQueryHandler : IRequestHandler<GetCategoryByIdQuery, Category?>
{
    private readonly IApplicationDbContext _context;
    public GetCategoryByIdQueryHandler(IApplicationDbContext context) => _context = context;
    public async Task<Category?> Handle(GetCategoryByIdQuery request, CancellationToken cancellationToken) =>
        await _context.Categories.Include(c => c.Products).AsNoTracking().FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
}
