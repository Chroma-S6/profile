using AutoMapper;
using Common;
using Common.Authentication;
using MassTransit;
using MediatR;
using Profile.Contract.Events;
using Profile.Domain.Repositories.Interfaces;

namespace Profile.UseCases.Features.DeleteCurrentUser;

public class DeleteCurrentUserHandler(
    IUserRepository repository,
    IMapper mapper,
    IAuthenticationUtility authenticationUtility,
    IPublishEndpoint publishEndpoint)
    : IRequestHandler<DeleteCurrentUserRequest, DeleteCurrentUserResponse>
{
    public async Task<DeleteCurrentUserResponse> Handle(DeleteCurrentUserRequest request,
        CancellationToken cancellationToken)
    {
        if (!authenticationUtility.TryGetUserId(out var userId))
            return new DeleteCurrentUserResponse(FailureType.User, ["No user found."]);

        if (!await repository.DeleteUser(userId!))
        {
            return new DeleteCurrentUserResponse(FailureType.Server, ["Failed to delete user."]);
        }

        await publishEndpoint.Publish(new UserDeleted(userId!), cancellationToken);

        return new DeleteCurrentUserResponse();
    }
}