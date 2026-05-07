using Application.Dtos.Category;
using Application.Interfaces;
using Domain.Entities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Application.Commands.Categories;

// ─── Add ───────────────────────────────────────────
public record AddCategoryCommand(CreateCategoryDto Dto) : IRequest<Guid>;
public class AddCategoryCommandHandler : IRequestHandler<AddCategoryCommand, Guid>
{
    private readonly IApplicationDbContext _context;
    public AddCategoryCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<Guid> Handle(AddCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = new Category { Id = Guid.NewGuid(), Name = request.Dto.Name, Description = request.Dto.Description };
        await _context.Categories.AddAsync(category, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return category.Id;
    }
}

// ─── Update ────────────────────────────────────────
public record UpdateCategoryCommand(UpdateCategoryDto Dto) : IRequest<bool>;
public class UpdateCategoryCommandHandler : IRequestHandler<UpdateCategoryCommand, bool>
{
    private readonly IApplicationDbContext _context;
    public UpdateCategoryCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<bool> Handle(UpdateCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == request.Dto.Id, cancellationToken);
        if (category == null) return false;
        category.Name = request.Dto.Name;
        category.Description = request.Dto.Description;
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}

// ─── Delete ────────────────────────────────────────
public record DeleteCategoryCommand(Guid Id) : IRequest<bool>;
public class DeleteCategoryCommandHandler : IRequestHandler<DeleteCategoryCommand, bool>
{
    private readonly IApplicationDbContext _context;
    public DeleteCategoryCommandHandler(IApplicationDbContext context) => _context = context;

    public async Task<bool> Handle(DeleteCategoryCommand request, CancellationToken cancellationToken)
    {
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == request.Id, cancellationToken);
        if (category == null) return false;
        _context.Categories.Remove(category);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }
}
