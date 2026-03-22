using Application.Common.Results;
using Application.DTOs;
using MediatR;

namespace Application.Features.Members.Queries.GetMemberCheckedOutBooks;

/// <summary>
/// Represents a query to retrieve the list of books currently checked out by a specific library member.
/// </summary>
/// <param name="MemberId">The unique identifier of the member whose checked out books are to be retrieved.</param>
public record GetMemberCheckedOutBooksQuery(Guid MemberId) : IRequest<Result<MemberCheckedOutBooksDto>>;
