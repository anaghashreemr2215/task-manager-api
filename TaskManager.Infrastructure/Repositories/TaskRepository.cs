using System.Security.Cryptography.X509Certificates;
using Microsoft.EntityFrameworkCore;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Domain.Entities;
using TaskManager.Infrastructure.Persistence;

namespace TaskManager.Infrastructure.Persistence.Repositories;

public class TaskRepository : ITaskRepository
{
//     TaskRepository : ITaskRepository
// public class TaskRepository : ITaskRepository
// This class is the concrete implementation of the interface we wrote in Application layer. 
//The : ITaskRepository means —
// "I promise to implement every method defined in that interface". 
// If any method is missing, the compiler will complain.
    private readonly AppDbContext _appDBContext;

    public TaskRepository(AppDbContext appDBContext)
    {
        _appDBContext=appDBContext;
    }

    // AppDbContext is injected — same Dependency Injection pattern as everywhere else. 
    // TaskRepository doesn't create the context itself, it receives it from outside.

    public async Task<TaskItem> AddAsync(TaskItem task)
    {
         await _appDBContext.Tasks.AddAsync(task);
         await _appDBContext.SaveChangesAsync();
         return task;
    }

//     SaveChangesAsync
// await _context.Tasks.AddAsync(task);
// await _context.SaveChangesAsync();
// This is a two step process:

// AddAsync — tells EF Core "track this object, it needs to be inserted"
// SaveChangesAsync — actually executes the SQL and commits to database

// Think of it like a shopping cart:
// AddAsync        → add item to cart
// SaveChangesAsync → checkout and pay
// Nothing hits the database until SaveChangesAsync is called.

    public async Task DeleteAsync(TaskItem task)
    {
         _appDBContext.Tasks.Remove(task);
         await _appDBContext.SaveChangesAsync();    
    }

    public async Task<bool> ExistsAsync(int id)
    {
        return await _appDBContext.Tasks.AnyAsync(a=>a.Id==id);
    }

//     AnyAsync
// return await _context.Tasks.AnyAsync(t => t.Id == id);
// Translates to:
// sql
//SELECT CASE WHEN EXISTS (SELECT 1 FROM Tasks WHERE Id = @id) 
// THEN 1 ELSE 0 END
// Much more efficient than fetching the whole object just to check if it exists.

    public async Task<IEnumerable<TaskItem>> GetAllAsync()
    {
        return await _appDBContext.Tasks.OrderByDescending(t=>t.CreatedAt).ToListAsync();
    }

//     _context.Tasks → the Tasks table.
// .OrderByDescending(t => t.CreatedAt) → newest tasks first.
// .ToListAsync() → executes the SQL query and returns results.
// EF Core translates this to:
//SELECT * FROM Tasks ORDER BY CreatedAt DESC

    public async Task<TaskItem?> GetByIdAsync(int id)
    {
        return await _appDBContext.Tasks.FindAsync(id);
    }

//     FindAsync vs FirstOrDefaultAsync
// csharpreturn await _context.Tasks.FindAsync(id);
// FindAsync is smarter than FirstOrDefaultAsync for finding by primary key — 
// it first checks EF Core's in-memory cache. If the object was already fetched in this request, 
// it returns it from memory without hitting the database again.
//  Always use FindAsync when searching by primary key.

    public async Task UpdateAsync(TaskItem task)
    {
         _appDBContext.Tasks.Update(task);
         await _appDBContext.SaveChangesAsync();
    }
}