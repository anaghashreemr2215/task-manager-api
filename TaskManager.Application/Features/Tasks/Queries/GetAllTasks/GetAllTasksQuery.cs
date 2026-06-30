using MediatR;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Application.DTOs;

namespace TaskManager.Application.Features.Tasks.Queries.GetAllTasks;

public record GetAllTasksQuery : IRequest<IEnumerable<TaskDto>>;

public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, IEnumerable<TaskDto>>
{
    private readonly ITaskRepository _repository;

    public GetAllTasksQueryHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<TaskDto>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
    {
        var tasks = await _repository.GetAllAsync();
        return tasks.Select(t => new TaskDto
        {
            Id = t.Id,
            Title = t.Title,
            Description = t.Description,
            Status = t.Status.ToString(),
            CreatedAt = t.CreatedAt,
            DueDate = t.DueDate,
            UpdatedAt = t.UpdatedAt
        });
    }
}


//**
// What every part means
// public record GetAllTasksQuery() : IRequest<IEnumerable<TaskDto>>
// This is the message — like a letter you drop in the postbox.
// record is a C# type perfect for messages — it's immutable (can't be changed after creation) and 
// lightweight.
// IRequest<IEnumerable<TaskDto>> tells MediatR — "whoever handles this query must 
// return a list of TaskDto"

// public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, IEnumerable<TaskDto>>
// This is the handler — the person who receives and processes the letter.
// IRequestHandler<GetAllTasksQuery, IEnumerable<TaskDto>> means:

// I handle GetAllTasksQuery messages
// I return IEnumerable<TaskDto>

// MediatR automatically connects the Query to this Handler. You never wire them up manually.

// The constructor
// csharppublic GetAllTasksQueryHandler(ITaskRepository repository)
// {
//     _repository = repository;
// }
// ITaskRepository is injected here — not TaskRepository (the concrete class). 
// The handler doesn't know or care about SQL Server. It just knows it can call GetAllAsync().

// The Handle method
// csharpvar tasks = await _repository.GetAllAsync();
// Fetches all tasks from database asynchronously.
// csharpreturn tasks.Select(t => new TaskDto { ... });
// Select is LINQ — it loops through every task and maps it from TaskItem (Entity) to TaskDto. This mapping
//  is deliberate — we choose exactly what to expose.

// CancellationToken cancellationToken
// This allows the operation to be cancelled — for example if the user closes the browser before the 
// response comes back. Always include it in async methods — it's a production best practice.
// //