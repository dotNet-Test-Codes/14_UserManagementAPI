using _14_UserManagementAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace _14_UserManagementAPI.Data
{
    public class ApplicationDBContext : DbContext
    {
        public ApplicationDBContext(DbContextOptions<ApplicationDBContext> option) : base(option)
        {

        }

        public DbSet<User> Users => Set<User>();
    }
}
