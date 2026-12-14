using _14_UserManagementAPI.Data;
using _14_UserManagementAPI.DTOs.Common;
using _14_UserManagementAPI.DTOs.User;
using _14_UserManagementAPI.Models;
using _14_UserManagementAPI.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace _14_UserManagementAPI.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDBContext _context;
        public UserRepository(ApplicationDBContext context)
        {
            _context = context;
        }

        public async Task<User> CreateUserAsync(User user, CancellationToken cancellationToken)
        {
            await _context.Users.AddAsync(user, cancellationToken);
            await _context.SaveChangesAsync(cancellationToken);

            return user;
        }

        public async Task<bool> DeleteUserAsync(User user, CancellationToken cancellationToken)
        {
            _context.Users.Remove(user);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<PagedResponse<User>> GetAllUsersAsync(UserQueryParameters userQuery, CancellationToken cancellationToken)
        {
            IQueryable<User> query = _context.Users.AsNoTracking();

            if (!string.IsNullOrWhiteSpace(userQuery.Search))
            {
                var searchText = userQuery.Search.Trim().ToLower();
                query = query.Where(x =>
                x.FirstName.Trim().ToLower().Contains(searchText) ||
                x.LastName.Trim().ToLower().Contains(searchText));
            }

            if (userQuery.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == userQuery.IsActive.Value);
            }

            if (!string.IsNullOrWhiteSpace(userQuery.City))
            {
                query = query.Where(x => x.City.Trim().ToLower().Contains(userQuery.City.Trim().ToLower()));
            }

            query = (userQuery.SortBy?.ToLower(), userQuery.SortOrder?.ToLower()) switch
            {
                ("firstname", "asc") => query.OrderBy(x => x.FirstName),
                ("firstname", "desc") => query.OrderByDescending(x => x.FirstName),

                ("lastname", "asc") => query.OrderBy(x => x.LastName),
                ("lastname", "desc") => query.OrderByDescending(x => x.LastName),

                ("city", "asc") => query.OrderBy(x => x.City),
                ("city", "desc") => query.OrderByDescending(x => x.City),

                _ => query.OrderByDescending(x => x.UpdatedAt ?? x.CreatedAt)
            };

            var totalCount = await query.CountAsync(cancellationToken);

            var pageNumber = Math.Max(1, userQuery.PageNumber);
            var pageSize = Math.Clamp(userQuery.PageSize, 1, 100);

            var users = await query
                .Skip((pageNumber - 1) & pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);

            return new PagedResponse<User>()
            {
                Items = users,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }

        public async Task<User?> GetUserByIdAsync(int id, CancellationToken cancellationToken)
        {
            return await _context.Users
                         .AsNoTracking()
                         .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
        }

        public async Task<bool> UpdateUserAsync(User user, CancellationToken cancellationToken)
        {
            _context.Users.Update(user);
            await _context.SaveChangesAsync(cancellationToken);

            return true;
        }
    }
}
