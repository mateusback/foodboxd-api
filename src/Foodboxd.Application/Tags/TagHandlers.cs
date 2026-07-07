using Foodboxd.Application.Common.Exceptions;
using Foodboxd.Application.Common.Interfaces;
using Foodboxd.Domain.Entities;
using DomainTag = Foodboxd.Domain.Entities.Tag;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Foodboxd.Application.Tags;

public record TagDto(Guid Id, string Name);

public record GetMyTagsQuery : IRequest<IReadOnlyList<TagDto>>;
public record CreateTagCommand(string Name) : IRequest<TagDto>;
public record DeleteTagCommand(Guid Id) : IRequest<Unit>;

public class GetMyTagsQueryHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<GetMyTagsQuery, IReadOnlyList<TagDto>>
{
    public async Task<IReadOnlyList<TagDto>> Handle(GetMyTagsQuery request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        return await db.Tags
            .AsNoTracking()
            .Where(t => t.UserId == currentUser.UserId)
            .OrderBy(t => t.Name)
            .Select(t => new TagDto(t.Id, t.Name))
            .ToListAsync(cancellationToken);
    }
}

public class CreateTagCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser, ITextNormalizer normalizer)
    : IRequestHandler<CreateTagCommand, TagDto>
{
    public async Task<TagDto> Handle(CreateTagCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var name = request.Name.Trim();
        var normalized = normalizer.Normalize(name);

        var exists = await db.Tags.AnyAsync(
            t => t.UserId == currentUser.UserId && t.NormalizedName == normalized,
            cancellationToken);

        if (exists)
            throw new ConflictException("Tag already exists.");

        var tag = new DomainTag
        {
            Id = Guid.NewGuid(),
            UserId = currentUser.UserId.Value,
            Name = name,
            NormalizedName = normalized
        };

        db.Tags.Add(tag);
        await db.SaveChangesAsync(cancellationToken);

        return new TagDto(tag.Id, tag.Name);
    }
}

public class DeleteTagCommandHandler(IApplicationDbContext db, ICurrentUserService currentUser)
    : IRequestHandler<DeleteTagCommand, Unit>
{
    public async Task<Unit> Handle(DeleteTagCommand request, CancellationToken cancellationToken)
    {
        if (currentUser.UserId is null)
            throw new UnauthorizedException("User is not authenticated.");

        var tag = await db.Tags
            .Include(t => t.Reviews)
            .FirstOrDefaultAsync(t => t.Id == request.Id && t.UserId == currentUser.UserId, cancellationToken)
            ?? throw new NotFoundException("Tag not found.");

        db.ReviewTags.RemoveRange(tag.Reviews);
        db.Tags.Remove(tag);
        await db.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
