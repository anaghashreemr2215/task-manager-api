// Why is this in Application and not Domain?
// Domain has no idea databases exist. The interface lives in Application because Application is the one that needs data — it defines what data operations it requires. Infrastructure then fulfills that need by implementing it.
// Application says: "I need GetAllAsync()"      → defines ITaskRepository
// Infrastructure says: "Here's how"             → implements TaskRepository

using TaskManager.Domain.Entities;

namespace TaskManager.Application.Common.Interfaces;

public interface ITaskRepository
{
     System.Threading.Tasks.Task<IEnumerable<TaskItem>> GetAllAsync();
    //Task<> return types
//Task<IEnumerable<TaskItem>> GetAllAsync();
// Task<T> means this is an async method — it won't block the thread while waiting for the database.
// This is how all database
//  calls should be written in .NET. The Async suffix is a naming convention — always name 
//async methods with Async at the end.
// IEnumerable<TaskItem>
// A read-only list of TaskItems. We use IEnumerable instead of List
//  because the caller only needs to loop through results — they don't need to add/remove items 
//  from the list.
   System.Threading.Tasks.Task<TaskItem?> GetByIdAsync(int id);

    // TaskItem? with the ?
// csharpTask<TaskItem?> GetByIdAsync(int id);
// The ? means this can return null — if no task with that ID exists, return null instead of 
///throwing an exception. The caller then decides what to do with a null result.
   System.Threading.Tasks.Task<TaskItem> AddAsync(TaskItem task);
    System.Threading.Tasks.Task UpdateAsync(TaskItem task);
    System.Threading.Tasks.Task DeleteAsync(TaskItem task);
    System.Threading.Tasks.Task<bool> ExistsAsync(int id);
}

// What every part means
// interface keyword
// An interface is a contract. It says "whoever implements me MUST provide these methods." 
//It defines WHAT needs to happen, not HOW.
// Think of it like a job description:
// Job Description (Interface)        Actual Employee (Implementation)
// ─────────────────────────────      ────────────────────────────────
// Must be able to GetAllTasks()  →   TaskRepository does it via EF Core
// Must be able to AddAsync()     →   TaskRepository saves to SQL Server
// Tomorrow if you switch to MongoDB — you write a new MongoTaskRepository that implements the 
//same interface. The Application layer doesn't change at all.