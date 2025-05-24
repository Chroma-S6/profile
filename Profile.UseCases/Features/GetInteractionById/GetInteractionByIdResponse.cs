using Common;
using Profile.UseCases.Common;

namespace Profile.UseCases.Features.GetInteractionById;

public record GetProfileByIdResponse(
    GetProfileResponse? Entity,
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public GetProfileByIdResponse(FailureType? FailureType = null, string? FailureReason = null)
        : this(null, FailureType, [FailureReason])
    {
    }
}