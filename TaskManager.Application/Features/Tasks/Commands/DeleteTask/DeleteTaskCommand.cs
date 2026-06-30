using MediatR;
using TaskManager.Application.Common.Interfaces;

namespace TaskManager.Application.Features.Tasks.Commands.DeleteTask;

public record DeleteTaskCommand(int id) : IRequest<Unit>;
//Unit--> represent void type since void is not valid return type in c#
public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, Unit>
{

    private readonly ITaskRepository _repository;
    public DeleteTaskCommandHandler(ITaskRepository repository)
    {
        _repository = repository;
    }

    public async Task<Unit> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
    {
        var task = await _repository.GetByIdAsync(request.id)
        ?? throw new KeyNotFoundException($"Task with ID {request.id} not found.");

        await _repository.DeleteAsync(task);

        return Unit.Value;
    }
}