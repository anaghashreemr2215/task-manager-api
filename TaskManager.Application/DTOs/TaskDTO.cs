namespace TaskManager.Application.DTOs;

public class TaskDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? DueDate { get; set; }
    public DateTime? UpdatedAt { get; set; }
}

// What is a DTO and why do we need it?
// You might wonder — we already have TaskItem in Domain, why create another class with almost the same properties?
// Here's why.

// TaskItem is a Domain Entity — it has rules and behaviour
// csharppublic string Title { get; private set; }  // private set!
// public void ChangeStatus(TaskStatus newStatus) // business method
// private TaskItem() { }  // private constructor
// It's designed to protect business rules. You can't just set properties freely on it.

// TaskDto is just a bag of data — no rules, no behaviour
// csharppublic string Title { get; set; }  // public set — anyone can set it
// It's designed purely to carry data over the wire to the client (Angular, Postman, mobile app).

// Real reason we never expose Entities directly from API
// Imagine your TaskItem entity tomorrow gets a new internal field:
// csharppublic string InternalAuditCode { get; private set; }
// This is sensitive — you never want to send it to the frontend.
// If you were returning TaskItem directly from your controller, you'd accidentally expose it. 
//With a DTO, you consciously choose exactly what to include:
// csharp// You control exactly what the API response looks like
// return new TaskDto
// {
//     Id = task.Id,
//     Title = task.Title,
//     Status = task.Status.ToString()
//     // InternalAuditCode is NOT here — never exposed
// };

// Also notice — Status is a string in DTO, not TaskStatus enum
// csharp// Entity
// public TaskStatus Status { get; private set; }  // enum

// // DTO
// public string Status { get; set; }  // string
// When sending data to Angular, you want "Todo" not 2. The frontend shouldn't need to 
//know about your C# enums. So you call .ToString() when mapping Entity → DTO.