using MediatR;
using FluentValidation;
using TaskManager.Application.Common.Interfaces;
using TaskManager.Application.DTOs;
using TaskManager.Domain.Entities;
using System.Security.Cryptography.X509Certificates;
using Microsoft.VisualBasic;

namespace TaskManager.Application.Features.Tasks.Commands.CreateTask;

public record CreateTaskCommand(
    string Title,
    string? Description,
    DateTime? DueDate
) : IRequest<TaskDto>;

public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
{
    public CreateTaskCommandValidator()
    {
        RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Title is required.")
                .MaximumLength(200).WithMessage("Title cannot exceed 200 characters.");

        RuleFor(d => d.DueDate)
        .GreaterThan(DateTime.UtcNow).WithMessage("Due date must be in the future.")
        .When(x => x.DueDate.HasValue);
    }
}

public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, TaskDto>
{
    private readonly ITaskRepository _repository;
    public CreateTaskCommandHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<TaskDto> Handle (CreateTaskCommand request,CancellationToken cancellationToken)
    {
        var task = TaskItem.Create(request.Title,request.Description,request.DueDate);

        var created = await _repository.AddAsync(task);
        return new TaskDto
        {
            Id = created.Id,
            Title = created.Title,
            Description = created.Description,
            Status = created.Status.ToString(),
            CreatedAt = created.CreatedAt,
            DueDate = created.DueDate
        };
    }

}


