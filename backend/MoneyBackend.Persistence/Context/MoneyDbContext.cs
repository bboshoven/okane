using System;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using MoneyBackend.Persistence.Entities;

namespace MoneyBackend.Persistence.Context
{
    public class MoneyDbContext : IdentityDbContext<User, IdentityRole<Guid>, Guid>
    {
        public MoneyDbContext()
        {
        }

        public MoneyDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Account> Account { get; set; } = null!;
        public DbSet<Attachment> Attachment { get; set; } = null!;
        public DbSet<Entities.Environment> Environment { get; set; } = null!;
        public DbSet<Label> Label { get; set; } = null!;
        public DbSet<Pool> Pool { get; set; } = null!;
        public DbSet<RecurringPool> RecurringPool { get; set; } = null!;
        public DbSet<RecurringTransaction> RecurringTransaction { get; set; } = null!;
        public DbSet<Transaction> Transaction { get; set; } = null!;
        public DbSet<TransactionAttachment> TransactionAttachment { get; set; } = null!;
        public DbSet<TransactionLabel> TransactionLabel { get; set; } = null!;
        public DbSet<User> User { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            if (modelBuilder is null)
            {
                throw new ArgumentNullException(nameof(modelBuilder));
            }

            modelBuilder.Entity<User>(i => i.ToTable("User"));
            modelBuilder.Entity<IdentityRole<Guid>>(i => i.ToTable("Role"));
            modelBuilder.Entity<IdentityUserRole<Guid>>(i => i.ToTable("UserRole"));
            modelBuilder.Entity<IdentityUserLogin<Guid>>(i => i.ToTable("UserLogin"));
            modelBuilder.Entity<IdentityUserClaim<Guid>>(i => i.ToTable("UserClaim"));
            modelBuilder.Entity<IdentityUserToken<Guid>>(i => i.ToTable("UserToken"));
            modelBuilder.Entity<IdentityRoleClaim<Guid>>(i => i.ToTable("RoleClaim"));

            modelBuilder.Entity<Account>(entity =>
            {
                entity.ToTable("Account");

                entity.HasOne(i => i.Environment)
                    .WithMany(i => i.Accounts)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Attachment>(entity =>
            {
                entity.ToTable("Attachment");

                entity.HasOne(i => i.Environment)
                    .WithMany(i => i.Attachments)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Entities.Environment>(entity =>
            {
                entity.ToTable("Environment");

                entity.HasOne(i => i.User)
                    .WithMany(i => i.Environments)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Label>(entity =>
            {
                entity.ToTable("Label");

                entity.HasOne(i => i.Environment)
                    .WithMany(i => i.Labels)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Pool>(entity =>
            {
                entity.ToTable("Pool");

                entity.HasOne(i => i.RecurringPool)
                    .WithMany(i => i!.Pools)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RecurringPool>(entity =>
            {
                entity.ToTable("RecurringPool");

                entity.HasOne(i => i.Environment)
                    .WithMany(i => i.RecurringPools)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RecurringTransaction>(entity =>
            {
                entity.ToTable("RecurringTransaction");

                entity.HasOne(i => i.Environment)
                    .WithMany(i => i.RecurringTransactions)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.ToTable("Transaction");

                entity.HasOne(i => i.Environment)
                    .WithMany(i => i.Transactions)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.Account)
                    .WithMany(i => i!.Transactions)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TransactionAttachment>(entity =>
            {
                entity.ToTable("TransactionAttachment");

                entity.HasKey(i => new { i.AttachmentId, i.TransactionId });

                entity.HasOne(i => i.Transaction)
                    .WithMany(i => i.Attachments)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.Attachment)
                    .WithMany(i => i.Transactions)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<TransactionLabel>(entity =>
            {
                entity.ToTable("TransactionLabel");

                entity.HasKey(i => new { i.LabelId, i.TransactionId });

                entity.HasOne(i => i.Transaction)
                    .WithMany(i => i.Labels)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.Label)
                    .WithMany(i => i.Transactions)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<PoolLabel>(entity =>
            {
                entity.ToTable("PoolLabel");

                entity.HasKey(i => new { i.LabelId, i.PoolId });

                entity.HasOne(i => i.Pool)
                    .WithMany(i => i.Labels)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.Label)
                    .WithMany(i => i.Pools)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<RecurringPoolLabel>(entity =>
            {
                entity.ToTable("RecurringPoolLabel");

                entity.HasKey(i => new { i.LabelId, i.RecurringPoolId });

                entity.HasOne(i => i.RecurringPool)
                    .WithMany(i => i.Labels)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(i => i.Label)
                    .WithMany(i => i.RecurringPools)
                    .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
