using System;
using System.Collections.Generic;
using System.Text;
using AIVideoCreator.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace AIVideoCreator.Infrastructure.Persistence
{
    public class GenerationDbContext : DbContext
    {

        public GenerationDbContext(
            DbContextOptions<GenerationDbContext> options
            )
            : base(options)
        {
            
        }


        public DbSet<GenerationJob> GenerationJobs => Set<GenerationJob>();

        public DbSet<VideoProject> VideoProjects => Set<VideoProject>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<GenerationJob>()
                .HasKey(job => job.GenerationId);

            modelBuilder.Entity<VideoProject>()
                .HasKey(project => project.GenerationId);

            modelBuilder.Entity<VideoProject>()
                .HasOne<GenerationJob>()
                .WithOne()
                .HasForeignKey<VideoProject>(project => project.GenerationId);
        }
    }
}
