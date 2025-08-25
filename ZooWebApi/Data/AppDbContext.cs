using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ZooWebApi.Data.Map;
using ZooWebApi.Models;

namespace ZooWebApi.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext (DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<AnimalsModel> AnimalsModel { get; set; } = default!;
        public DbSet<WorkersModel> WorkersModel {  get; set; } = default!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfiguration(new WorkersMap());

            base.OnModelCreating(modelBuilder);
        }
    }
}