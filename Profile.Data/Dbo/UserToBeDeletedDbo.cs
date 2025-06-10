using Profile.Domain;

namespace Profile.Data.Dbo;

public class UserToBeDeletedDbo
{
    public string Id { get; set; }
    public bool PostDataIsDeleted { get; set; }
    public bool InteractionDataIsDeleted { get; set; }
}