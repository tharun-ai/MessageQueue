using MessageQueue.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MessageQueue.Data
{
    public class QueueDbContext : DbContext
    {
        public QueueDbContext(DbContextOptions<QueueDbContext> options) : base(options)
        {

        }

        public DbSet<ApiRequestQueue> ApiRequestQueues { get; set; }
        public DbSet<ApiRequestQueueLog> ApiRequestQueueLogs { get; set; } = null!;
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<ApiRequestQueue>()
    .ToTable("ApiRequestQueue", t => t.HasTrigger("trg_ApiRequestQueue_Log"));
            modelBuilder.Entity<ApiRequestQueue>(entity =>
            {
                entity.ToTable("ApiRequestQueue");

                // PRIMARY KEY
                entity.HasKey(e => e.Id);

                entity.Property(e => e.Id)
                      .ValueGeneratedOnAdd();

                // REQUIRED FIELDS
                entity.Property(e => e.HttpMethod)
                      .HasMaxLength(10)
                      .IsRequired();

                entity.Property(e => e.Url)
                      .HasMaxLength(2000)
                      .IsRequired();

                // STATUS
                entity.Property(e => e.Status)
                      .HasDefaultValue(0)
                      .IsRequired();

                // TIMESTAMPS
                entity.Property(e => e.CreatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");

                entity.Property(e => e.UpdatedAt)
                      .HasDefaultValueSql("GETUTCDATE()");

                // PERFORMANCE INDEX
                entity.HasIndex(e => new { e.Status, e.CreatedAt });
            });
        }
    }
}
