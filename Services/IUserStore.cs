using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

public interface IUserStore
{
    UsersPageResponse GetPage(int page, int pageSize);
    UserResponse? GetById(int id);
    UserWriteResult Create(CreateUserRequest request);
    UserWriteResult Update(int id, UpdateUserRequest request);
    bool Delete(int id);
}

public sealed record UserWriteResult(UserResponse? User, bool Conflict);
