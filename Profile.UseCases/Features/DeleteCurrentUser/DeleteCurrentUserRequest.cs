using FluentValidation;
using MediatR;
using Profile.UseCases.Features.GetInteractionById;

namespace Profile.UseCases.Features.DeleteCurrentUser;

public record DeleteCurrentUserRequest() : IRequest<DeleteCurrentUserResponse>;

public class DeleteCurrentUserRequestValidator : AbstractValidator<DeleteCurrentUserRequest>
{
    public DeleteCurrentUserRequestValidator()
    {
    }
}