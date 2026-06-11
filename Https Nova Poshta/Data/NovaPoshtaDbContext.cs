using Https_Nova_Poshta.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Https_Nova_Poshta.Data;

    public class NovaPoshtaDbContext : DbContext
    {
    public DbSet<AreaEntity> Areas { get; set; }
    public DbSet<CityEntity>  Cities { get; set; }
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        string dbPath = Path.GetFullPath(Path.Combine(AppContext.BaseDirectory, "../../../novaposhta.db"));
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
    }
}

