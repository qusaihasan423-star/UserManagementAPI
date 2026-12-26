using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public sealed class UserStore : IUserStore
{
    private readonly object _sync = new();
    private readonly Dictionary<int, User> _users = new()
    {
        [1] = new User { Id = 1, Name = "Alice", Age = 25, Email = "alice@example.com" },
        [2] = new User { Id = 2, Name = "Bob", Age = 30, Email = "bob@example.com" }
    };
    private readonly List<int> _orderedIds = [1, 2];
    private readonly Dictionary<string, int> _emailToId = new(StringComparer.OrdinalIgnoreCase)
    {
        ["alice@example.com"] = 1,
        ["bob@example.com"] = 2
    };
    private int _nextId = 3;

    public UsersPageResponse GetPage(int page, int pageSize)
    {
        lock (_sync)
        {
            var start = (long)(page - 1) * pageSize;
            var users = new List<UserResponse>();
            for (var index = (int)Math.Min(start, _orderedIds.Count);
                 index < _orderedIds.Count && users.Count < pageSize;
                 index++)
            {
                users.Add(ToResponse(_users[_orderedIds[index]]));
            }

            return new UsersPageResponse(page, pageSize, _users.Count, users);
        }
    }

    public UserResponse? GetById(int id)
    {
        lock (_sync)
        {
            return _users.TryGetValue(id, out var user) ? ToResponse(user) : null;
        }
    }

    public UserWriteResult Create(CreateUserRequest request)
    {
        lock (_sync)
        {
            var email = request.Email!.Trim();
            if (_emailToId.ContainsKey(email))
            {
                return new UserWriteResult(null, Conflict: true);
            }

            var user = new User
            {
                Id = _nextId++,
                Name = request.Name!.Trim(),
                Email = email,
                Age = request.Age
            };
            _users.Add(user.Id, user);
            _orderedIds.Add(user.Id);
            _emailToId.Add(email, user.Id);
            return new UserWriteResult(ToResponse(user), Conflict: false);
        }
    }

    public UserWriteResult Update(int id, UpdateUserRequest request)
    {
        lock (_sync)
        {
            if (!_users.TryGetValue(id, out var user))
            {
                return new UserWriteResult(null, Conflict: false);
            }

            var email = request.Email!.Trim();
            if (_emailToId.TryGetValue(email, out var existingId) && existingId != id)
            {
                return new UserWriteResult(null, Conflict: true);
            }

            _emailToId.Remove(user.Email);
            user.Name = request.Name!.Trim();
            user.Email = email;
            user.Age = request.Age;
            _emailToId.Add(email, id);
            return new UserWriteResult(ToResponse(user), Conflict: false);
        }
    }

    public bool Delete(int id)
    {
        lock (_sync)
        {
            if (!_users.Remove(id, out var user))
            {
                return false;
            }

            _orderedIds.Remove(id);
            _emailToId.Remove(user.Email);
            return true;
        }
    }

    private static UserResponse ToResponse(User user) =>
        new(user.Id, user.Name, user.Email, user.Age);
}
