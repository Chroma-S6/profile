namespace Profile.Domain.Entities;

public class ProfileEntity
{
    public Guid Id { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string OwnerUserId { get; set; } = string.Empty;
}