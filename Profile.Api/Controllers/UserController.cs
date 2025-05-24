using Common;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Profile.UseCases.Features.DeleteCurrentUser;

namespace Profile.Api.Controllers;

[ApiController]
[Route("/api/user")]
public class UserController(IMediator mediator) : ControllerBase
{
    [HttpDelete]
    public async Task<ActionResult<DeleteCurrentUserResponse>> DeleteUser()
    {
        var response = await mediator.Send(new DeleteCurrentUserRequest());
        return response.FailureType switch
        {
            null => Ok(response),
            FailureType.User => BadRequest(response),
            _ => StatusCode(500, response)
        };
    }
}