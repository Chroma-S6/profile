namespace Profile.Contract.Events;

public record ProfileCreated(Guid Id, string OwnerUserId, string DisplayName);