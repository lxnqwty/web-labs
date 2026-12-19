using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Ticket> Activities => Set<Ticket>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<ActivityStatus> Statuses => Set<ActivityStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("roles");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique().HasDatabaseName("IX_roles_code");
            entity.HasData(
                new Role { Id = 1, Code = "Student" },
                new Role { Id = 2, Code = "Reviewer" },
                new Role { Id = 3, Code = "Manager" });
        });

        modelBuilder.Entity<ActivityStatus>(entity =>
        {
            entity.ToTable("statuses");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(x => x.Code).HasColumnName("code").HasMaxLength(20).IsRequired();
            entity.HasIndex(x => x.Code).IsUnique().HasDatabaseName("IX_statuses_code");
            entity.HasData(
                new ActivityStatus { Id = 1, Code = "New" },
                new ActivityStatus { Id = 2, Code = "InProgress" },
                new ActivityStatus { Id = 3, Code = "Closed" },
                new ActivityStatus { Id = 4, Code = "Cancelled" });
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("users");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(160).IsRequired();
            entity.Property(x => x.Login).HasColumnName("login").HasMaxLength(80).IsRequired();
            entity.Property(x => x.RoleId).HasColumnName("role_id");
            entity.Property(x => x.PasswordHash).HasColumnName("password_hash").HasMaxLength(500).IsRequired();
            entity.HasIndex(x => x.Login).IsUnique().HasDatabaseName("IX_users_login");
            entity.HasIndex(x => x.RoleId).HasDatabaseName("IX_users_role_id");
            entity.HasOne(x => x.Role).WithMany().HasForeignKey(x => x.RoleId).OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.ToTable("categories");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(x => x.Name).HasColumnName("name").HasMaxLength(100).IsRequired();
            entity.HasIndex(x => x.Name).IsUnique().HasDatabaseName("IX_categories_name");
        });

        modelBuilder.Entity<Ticket>(entity =>
        {
            entity.ToTable("activities");
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            entity.Property(x => x.Number).HasColumnName("number").UseIdentityByDefaultColumn();
            entity.Property(x => x.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
            entity.Property(x => x.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
            entity.Property(x => x.CategoryId).HasColumnName("category_id");
            entity.Property(x => x.StatusId).HasColumnName("status_id");
            entity.Property(x => x.CreatedAt).HasColumnName("created_at").HasDefaultValueSql("now()");
            entity.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            entity.Property(x => x.AssigneeUserId).HasColumnName("assignee_user_id");
            entity.HasIndex(x => x.CategoryId).HasDatabaseName("activities_category_id_idx");
            entity.HasIndex(x => x.StatusId).HasDatabaseName("activities_status_id_idx");
            entity.HasIndex(x => x.CreatedByUserId).HasDatabaseName("IX_activities_created_by_user_id");
            entity.HasIndex(x => x.AssigneeUserId).HasDatabaseName("IX_activities_assignee_user_id");
            entity.HasIndex(x => x.CreatedAt).IsDescending().HasDatabaseName("activities_created_at_idx");
            entity.HasCheckConstraint("activities_title_check", "char_length(title) BETWEEN 5 AND 80");
            entity.HasCheckConstraint("activities_description_check", "char_length(description) BETWEEN 10 AND 500");
            entity.HasOne(x => x.Category).WithMany()
                .HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.Status).WithMany()
                .HasForeignKey(x => x.StatusId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.CreatedByUser).WithMany()
                .HasForeignKey(x => x.CreatedByUserId).OnDelete(DeleteBehavior.Restrict);
            entity.HasOne(x => x.AssigneeUser).WithMany()
                .HasForeignKey(x => x.AssigneeUserId).OnDelete(DeleteBehavior.Restrict);
        });
    }
}
