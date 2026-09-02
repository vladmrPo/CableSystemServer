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
        public DbSet<CableRoute> CableRoutes { get; set; }
        public DbSet<CableRouteSegment> CableRouteSegments { get; set; }
        public DbSet<ProjectSettings> ProjectSettings { get; set; }
        public DbSet<RouteSegment> RouteSegments { get; set; }
        public DbSet<WorkObject> WorkObjects { get; set; }
        public DbSet<WorkProject> WorkProjects { get; set; }
        public DbSet<MaterialRegistry> RegistryMaterials {  get; set; }
        public DbSet<ProjectAvailableMaterial> ProjectAvailableMaterials { get; set; }
        public DbSet<ProjectMaterial> ProjectMaterials { get; set; }
        public DbSet<VFullSegmentList> VFullSegmentList { get; set; }
        public DbSet<VProjectMaterialsSummary> VProjectMaterialsSummary { get; set; }
        //добавлены в последний раз для создания формы заполнения каталогов
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<CableType> CableTypes { get; set; }
        public DbSet<ConduitType> ConduitTypes { get; set; }
        public DbSet<ConduitSize> ConduitSizes { get; set; }
        public DbSet<CableProperties> CableProperties { get; set; }
        public DbSet<MaterialType> MaterialTypes { get; set; }
        public DbSet<UnitOfMeasure> UnitsOfMeasure { get; set; }
        public DbSet<CableCatalog> CableCatalogs { get; set; }
        public DbSet<ConduitCatalog> ConduitCatalogs { get; set; }
        public DbSet<FastenerCatalog> FastenerCatalogs { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // "HasKey" говорит: вот эти два поля вместе — уникальный идентификатор строки
            modelBuilder.Entity<ProjectSettings>()
                .HasKey(ps => new { ps.IdProject, ps.KeyParameter });

            // Если имена в БД отличаются (например, id_project), можно уточнить маппинг:
            modelBuilder.Entity<ProjectSettings>()
                .Property(ps => ps.IdProject).HasColumnName("id_project");

            modelBuilder.Entity<ProjectSettings>()
                .Property(ps => ps.KeyParameter).HasColumnName("key_parameter");

            modelBuilder.Entity<VProjectMaterialsSummary>(entity =>
            {
                entity.HasNoKey(); // Сообщаем EF Core, что ключа нет и искать Id в базе не нужно
                entity.ToView("v_project_materials_summary");
            });

            modelBuilder.Entity<MaterialRegistry>()
                 .HasOne(m => m.CableCatalog)
                 .WithOne(c => c.MaterialRegistry)
                 .HasForeignKey<CableCatalog>(c => c.IdRegistry);

            modelBuilder.Entity<MaterialRegistry>()
                .HasOne(m => m.ConduitCatalog)
                .WithOne(c => c.MaterialRegistry)
                .HasForeignKey<ConduitCatalog>(c => c.IdRegistry);

            modelBuilder.Entity<MaterialRegistry>()
                .HasOne(m => m.FastenerCatalog)
                .WithOne(f => f.MaterialRegistry)
                .HasForeignKey<FastenerCatalog>(f => f.IdRegistry);

            modelBuilder.Entity<MaterialRegistry>()
                .Ignore(m => m.Manufacturer);

            base.OnModelCreating(modelBuilder);
        }

    }
}
