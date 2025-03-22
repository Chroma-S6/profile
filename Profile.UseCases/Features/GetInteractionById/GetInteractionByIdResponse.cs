using Common;
using Profile.UseCases.Common;

namespace Profile.UseCases.Features.GetProfileById;

public record GetProfileByIdResponse(
    GetProfileResponse? Entity,
    FailureType? FailureType = null,
    string? FailureReason = null)
    : BaseResponse(FailureType, FailureReason)
{
    public GetProfileByIdResponse(FailureType? FailureType = null, string? FailureReason = null)
        : this(null, FailureType, FailureReason)
    {
    }
}