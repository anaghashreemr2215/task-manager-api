using System.Reflection;
using TaskStatus = TaskManager.Domain.Enums.TaskStatus;

namespace TaskManager.Domain.Entities;

public class TaskItem
{

//     private seton all properties
// csharppublic string Title { get; private set; }
// get is public — anyone can READ the title.
// private set means only code INSIDE this class can change it.
// This protects your entity from being modified accidentally from outside.
    public int Id {get;private set;}
    public string Title{get;private set;}=String.Empty;
    public string? Description { get; private set; }
    public TaskStatus Status { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime? DueDate { get; private set; }
    public DateTime? UpdatedAt { get; private set; }


// private TaskItem() { }
// An empty private constructor. This blocks anyone from doing:
// csharpvar task = new TaskItem(); // ❌ compiler error — constructor is private
// They're forced to use the Create() method instead, which validates the data.
    private TaskItem()
    {
    }


//     public static TaskItem Create(...)
// This is the Factory Pattern you mentioned knowing in your interview answers.
// csharpvar task = TaskItem.Create("My Task", null, null); // ✅ only valid way
// The factory method guarantees a TaskItem can never exist in an invalid state. Title can never be empty, Status is always set to Todo on creation — these rules are enforced here.

    public static TaskItem Create(string title,string? description,DateTime? dueDate)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannpot be empty",nameof(title));
        }
        return new TaskItem
        {
          Title = title,
          Description=description,
          Status= TaskStatus.Todo,
          CreatedAt = DateTime.UtcNow,
          DueDate=dueDate  
        };
    }

    public void UpdateDetails(string title,string? description,DateTime? dueDate)
    {
         if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Title cannpot be empty",nameof(title));
        }
        Title = title;
        Description=description;
        Status= TaskStatus.Todo;
        CreatedAt = DateTime.UtcNow;
        DueDate=dueDate;
    }



// ChangeStatus() business rule
// csharpif (Status == TaskStatus.Cancelled && newStatus != TaskStatus.Cancelled)
//     throw new InvalidOperationException("Cannot reopen a cancelled task.");
// This is a business rule living on the entity itself. The entity protects its own integrity. 
// This is called a Rich Domain Model — entities have behaviour, not just data.
    public void ChangeStatus(TaskStatus newStatus)
    {
        if (Status == TaskStatus.Cancelled && newStatus != TaskStatus.Cancelled)
            throw new InvalidOperationException("Cannot reopen a cancelled task.");

        Status = newStatus;
        UpdatedAt = DateTime.UtcNow;
    }
}