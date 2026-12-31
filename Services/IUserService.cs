using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserService
{
    IReadOnlyList<UserResponse> GetAll(CancellationToken cancellationToken);
    UserResponse? GetById(Guid id, CancellationToken cancellationToken);
    UserResponse Create(CreateUserRequest request, CancellationToken cancellationToken);
    UserResponse? Update(Guid id, UpdateUserRequest request, CancellationToken cancellationToken);
    bool Delete(Guid id, CancellationToken cancellationToken);
}
