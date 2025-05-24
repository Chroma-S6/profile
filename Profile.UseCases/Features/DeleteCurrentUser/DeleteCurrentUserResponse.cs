using Common;

namespace Profile.UseCases.Features.DeleteCurrentUser;

public record DeleteCurrentUserResponse(
    FailureType? FailureType = null,
    IEnumerable<string>? FailureReasons = null)
    : BaseResponse(FailureType, FailureReasons)
{
    public DeleteCurrentUserResponse(FailureType FailureType, string failureReason)
        : this(FailureType, [failureReason])
    {
    }
}