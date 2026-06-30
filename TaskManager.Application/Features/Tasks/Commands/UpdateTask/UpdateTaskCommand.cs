using TaskManager.Application.Common.Interfaces;
using TaskManager.Domain.Entities;
using MediatR;
using FluentValidation;
using TaskStatusEnum = TaskManager.Domain.Enums.TaskStatus;
using TaskManager.Application.DTOs;


namespace TaskManager.Application.Features.Tasks.Commands.UpdateTask;

public record UpdateTaskCommand(int Id,
    string Title,
    string? Description,
    DateTime? DueDate,
    TaskStatusEnum Status
):IRequest<TaskDto>;


public class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
{
    public UpdateTaskCommandValidator()
    {
        RuleFor(x=>x.Id).GreaterThan(0).WithMessage("Invalid task ID.");
        RuleFor(x=>x.Title).NotEmpty().WithMessage("Title is required").
        MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("Invalid status value.");
    }
}

public class UpdateTaskCommandHandler : IRequestHandler<UpdateTaskCommand, TaskDto>
{
    private ITaskRepository _repository;
    public UpdateTaskCommandHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskDto> Handle (UpdateTaskCommand request,CancellationToken cancellationToken)
    {
        var task = await _repository.GetByIdAsync(request.Id)
        ?? throw new KeyNotFoundException($"Task with ID {request.Id} not found.");

        task.UpdateDetails(request.Title,request.Description,request.DueDate);
        task.ChangeStatus(request.Status);

        await _repository.UpdateAsync(task);

        return new TaskDto
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status.ToString(),
            CreatedAt = task.CreatedAt,
            DueDate = task.DueDate,
            UpdatedAt = task.UpdatedAt
        };
    }

}