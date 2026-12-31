using System.Collections.Concurrent;
using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public sealed class UserService : IUserService
{
    private readonly ConcurrentDictionary<Guid, UserResponse> _users = new();

    public IReadOnlyList<UserResponse> GetAll(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _users.Values.OrderBy(user => user.LastName).ThenBy(user => user.FirstName).ToArray();
    }

    public UserResponse? GetById(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _users.GetValueOrDefault(id);
    }

    public UserResponse Create(CreateUserRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var now = DateTimeOffset.UtcNow;
        var user = new UserResponse(
            Guid.NewGuid(),
            request.FirstName,
            request.LastName,
            request.Email,
            request.Department,
            now,
            now);

        _users[user.Id] = user;
        return user;
    }

    public UserResponse? Update(Guid id, UpdateUserRequest request, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        while (_users.TryGetValue(id, out var existing))
        {
            var updated = existing with
            {
                FirstName = request.FirstName,
                LastName = request.LastName,
                Email = request.Email,
                Department = request.Department,
                UpdatedAt = DateTimeOffset.UtcNow
            };

            if (_users.TryUpdate(id, updated, existing))
            {
                return updated;
            }
        }

        return null;
    }

    public bool Delete(Guid id, CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        return _users.TryRemove(id, out _);
    }
}
