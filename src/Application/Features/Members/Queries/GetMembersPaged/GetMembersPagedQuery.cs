using Application.Common.Pagination;
using Application.Common.Results;
using Application.DTOs;
using MediatR;

namespace Application.Features.Members.Queries.GetMembersPaged;

/// <summary>
/// Query to get members with pagination and optional filtering.
/// </summary>
public sealed record GetMembersPagedQuery : PaginationRequest, IRequest<Result<PagedResult<MemberListDto>>>
{
    /// <summary>
    /// Gets or sets the member ID filter.
    /// </summary>
    public Guid? MemberId { get; set; }

    /// <summary>
    /// Gets or sets the first name filter.
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// Gets or sets the last name filter.
    /// </summary>
    public string? LastName { get; set; }

    /// <summary>
    /// Gets or sets the email filter.
    /// </summary>
    public string? Email { get; set; }
}