namespace Portal.API.Models;

public sealed class UpdateProfileRequest
{
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public string PhoneNumber { get; set; } = "";
    public DateTime? DateOfBirth { get; set; }
}
