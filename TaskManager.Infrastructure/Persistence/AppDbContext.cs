using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskStatusEnum = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    //DbContext
// public class AppDbContext : DbContext
// DbContext is EF Core's main class — it represents your database connection and session. 
// Think of it as the gateway to your database. Every database operation goes through this class.

    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

// Constructor
// public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
// The connection string and database provider (SQL Server) are passed in from outside via options.
// We configure this in Program.cs later. 
// The context itself doesn't hardcode any connection details — that's good practice.

    public DbSet<TaskItem> Tasks => Set<TaskItem>();

//     DbSet<TaskItem>
// public DbSet<TaskItem> Tasks => Set<TaskItem>();
// DbSet represents a database table. This line tells EF Core — 
// "there is a table called Tasks and each row maps to a TaskItem object".
// When you write:
// _context.Tasks.ToListAsync()
// EF Core translates that to:
// SELECT * FROM Tasks
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.ToTable("Tasks");
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Id).ValueGeneratedOnAdd();
            entity.Property(t => t.Title).IsRequired().HasMaxLength(200);
            entity.Property(t => t.Description).HasMaxLength(1000);
            entity.Property(t => t.Status).HasConversion<string>().HasMaxLength(50);
            entity.Property(t => t.CreatedAt).IsRequired();
        });
    }

// OnModelCreating
// This is where you configure how your C# class maps to the database table — 
// without putting any database attributes on your Domain Entity.
// csharpentity.ToTable("Tasks");              // table name in DB
// entity.HasKey(t => t.Id);            // primary key
// entity.Property(t => t.Id)
//       .ValueGeneratedOnAdd();         // auto increment
// entity.Property(t => t.Title)
//       .IsRequired()                   // NOT NULL in DB
//       .HasMaxLength(200);             // VARCHAR(200)
// entity.Property(t => t.Status)
//       .HasConversion<string>()        // store "Todo" not 1
//       .HasMaxLength(50);
// Why configure here and not on the Entity?
// Remember — Domain entities must stay clean with zero framework dependencies. 
// If you put [Required] or [MaxLength] on TaskItem, you'd be importing EF Core 
// into your Domain layer — which breaks Clean Architecture.
// So all database configuration lives here in Infrastructure instead.
}

