using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Profile.Api.Controllers;

[ApiController]
[Route("/api/profile")]
public class ProfileController(IMediator mediator) : ControllerBase
{

}