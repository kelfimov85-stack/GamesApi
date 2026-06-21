using Microsoft.EntityFrameworkCore;
using GamesApi.Models;

namespace GamesApi.Data
{
    public class ApiContext : DbContext
    {
        public ApiContext(DbContextOptions<ApiContext> options) : base(options) { }

        public DbSet<Game> Games => Set<Game>();
    }
}
