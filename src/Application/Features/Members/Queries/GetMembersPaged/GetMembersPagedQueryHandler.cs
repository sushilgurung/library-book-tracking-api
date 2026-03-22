using Application.Common.Pagination;
using Application.Common.Results;
using Application.DTOs;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Application.Features.Members.Queries.GetMembersPaged;

/// <summary>
/// Handles queries for retrieving a paged list of members based on filter criteria.
/// </summary>
public class GetMembersPagedQueryHandler : IRequestHandler<GetMembersPagedQuery, Result<PagedResult<MemberListDto>>>
{
    private readonly IApplicationDbContext _context;
    private readonly ILogger<GetMembersPagedQueryHandler> _logger;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetMembersPagedQueryHandler"/> class.
    /// </summary>
    /// <param name="context">The application database context.</param>
    /// <param name="logger">The logger instance.</param>
    public GetMembersPagedQueryHandler(
        IApplicationDbContext context,
        ILogger<GetMembersPagedQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    /// <summary>
    /// Handles the paged member query and returns filtered members.
    /// </summary>
    /// <param name="request">The query request.</param>
    /// <param name="cancellationToken">A cancellation token.</param>
    /// <returns>A paged result containing members that match the filter criteria.</returns>
    public async Task<Result<PagedResult<MemberListDto>>> Handle(GetMembersPagedQuery request, CancellationToken cancellationToken)
    {
        try
        {
            _logger.LogInformation(
                "Starting {FunctionName} with MemberId: {MemberId}, FirstName: {FirstName}, LastName: {LastName}, Email: {Email}, PageNumber: {PageNumber}, PageSize: {PageSize}",
                nameof(GetMembersPagedQueryHandler),
                request.MemberId,
                request.FirstName,
                request.LastName,
                request.Email,
                request.ValidatedPageNumber,
                request.ValidatedPageSize);

            IQueryable<MemberListDto> membersQuery =
                from member in _context.Members
                where
                (
                    (!request.MemberId.HasValue || member.Id == request.MemberId.Value) &&
                    (string.IsNullOrWhiteSpace(request.FirstName) || member.FirstName.Contains(request.FirstName)) &&
                    (string.IsNullOrWhiteSpace(request.LastName) || member.LastName.Contains(request.LastName)) &&
                    (string.IsNullOrWhiteSpace(request.Email) || member.Email.Contains(request.Email))
                )
                select new MemberListDto
                {
                    MemberId = member.Id,
                    FirstName = member.FirstName,
                    LastName = member.LastName,
                    Email = member.Email
                };

            int totalCount = await membersQuery.CountAsync(cancellationToken);

            if (totalCount == 0)
            {
                _logger.LogInformation("No members found matching the filters");
                return Result.Success(PagedResult<MemberListDto>.Empty(request.ValidatedPageNumber, request.ValidatedPageSize));
            }

            List<MemberListDto> members = await membersQuery
                .OrderBy(member => member.FirstName)
                .ThenBy(member => member.LastName)
                .Skip(request.Skip)
                .Take(request.ValidatedPageSize)
                .ToListAsync(cancellationToken);

            PagedResult<MemberListDto> pagedResult = PagedResult<MemberListDto>.Create(
                members,
                request.ValidatedPageNumber,
                request.ValidatedPageSize,
                totalCount);

            _logger.LogInformation(
                "Retrieved {Count}/{TotalCount} members (Page {PageNumber}/{TotalPages})",
                pagedResult.Items.Count,
                pagedResult.TotalCount,
                pagedResult.PageNumber,
                pagedResult.TotalPages);

            return Result.Success(pagedResult);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Error occurred in {FunctionName}. Error: {ErrorMessage}",
                nameof(GetMembersPagedQueryHandler),
                ex.Message);
            return Result.Failure<PagedResult<MemberListDto>>(new Error(
                "Members.UnexpectedError",
                "An unexpected error occurred while retrieving members",
                ErrorType.Failure));
        }
    }
}