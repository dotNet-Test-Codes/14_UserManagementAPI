using _14_UserManagementAPI.DTOs.Common;
using _14_UserManagementAPI.DTOs.User;
using _14_UserManagementAPI.Models;

namespace _14_UserManagementAPI.Repositories.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetUserByIdAsync(int id, CancellationToken cancellationToken);
        Task<PagedResponse<User>> GetAllUsersAsync(UserQueryParameters userQuery, CancellationToken cancellationToken);
        Task<User> CreateUserAsync(User user, CancellationToken cancellationToken);
        Task<bool> UpdateUserAsync(User user, CancellationToken cancellationToken);
        Task<bool> DeleteUserAsync(User user, CancellationToken cancellationToken);
    }
}
