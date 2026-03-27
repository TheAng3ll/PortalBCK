namespace Portal.Application.Abstractions.Identity;

public interface ICurrentUserService
{
    Guid? UserId { get; }
}
