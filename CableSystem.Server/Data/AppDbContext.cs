using Microsoft.EntityFrameworkCore;
using CableSystem.Server.Data;
using CableSystem.Server.Models;

namespace CableSystem.Server.Data
{
    // Наследуемся от встроенного класса контекста
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
            // Здесь мы указываем, какие классы станут таблицами в базе
        public DbSet<RouteSegment> RouteSegments { get; set; }
        public DbSet<CableRouteSegment> CableRouteSegments { get; set; }
        public DbSet<CableRoute> CableRoutes { get; set; }
        public DbSet<WorkObject> WorkObjects { get; set; }
        public DbSet<WorkProject> WorkProjects { get; set; }


    }
}
