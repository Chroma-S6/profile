using FluentValidation;
using MediatR;

namespace Profile.UseCases.Features.GetProfileById;

public record GetProfileByIdRequest(Guid Id) : IRequest<GetProfileByIdResponse>;

public class GetProfileByIdRequestValidator : AbstractValidator<GetProfileByIdRequest>
{
    public GetProfileByIdRequestValidator()
    {
        RuleFor(p => p.Id).NotEqual(Guid.Empty).WithMessage("Id cannot be empty");
    }
}