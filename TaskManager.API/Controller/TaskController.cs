using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.Features;
using TaskManager.Application.Features.Tasks.Commands.CreateTask;
using TaskManager.Application.Features.Tasks.Commands.UpdateTask;
using TaskManager.Application.Features.Tasks.Commands.DeleteTask;
using TaskManager.Application.Features.Tasks.Queries.GetAllTasks;
using TaskManager.Domain.Enums;

namespace TaskManager.API.Controllers;


[ApiController]
[Route("api/v1/tasks")]
[AllowAnonymous]//Removed authorize temporarily for testing purpose

public class TasksController : ControllerBase
{
    private readonly IMediator _mediator;
    public TasksController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _mediator.Send(new GetAllTasksQuery());
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody]CreateTaskCommand createTaskCommand)
    {
        var result = await _mediator.Send(createTaskCommand);
        return CreatedAtAction(nameof(GetAll),new {id = result.Id},result );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody]UpdateTaskCommand updateTaskCommand)
    {
        if(id != updateTaskCommand.Id)
            return BadRequest("Id in URL doesnt match Id in body");
        var result = await _mediator.Send(updateTaskCommand);
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id,DeleteTaskCommand deleteTaskCommand)
    {
        var result = await _mediator.Send(deleteTaskCommand);
        return NoContent();
    }
}


////
/// [ApiController]
// What every part means
// [ApiController]

// Tells .NET this is an API controller. Enables automatic model validation,
//  automatic 400 responses, and [FromBody] inference.

// [Route("api/v1/[controller]")]

// Sets the base URL for all endpoints in this controller.

// [controller] is replaced automatically with the controller name minus "Controller":
// TasksController → Tasks
// Full route → api/v1/tasks

// [Authorize]

// Every endpoint in this controller requires a valid JWT token. If no token is provided 
// → 401 Unauthorized automatically. No code needed — just this one attribute.

// IMediator _mediator

// This is the only dependency the controller has. It knows nothing about repositories, 
// handlers, or database. It just sends messages:
// csharpawait _mediator.Send(new GetAllTasksQuery());
// MediatR finds the right handler and runs it. Controller doesn't care how.

// HTTP methods explained
// Attribute                   HTTP Method. When to use
// [HttpGet]                   GET          Fetching data
// [HttpPost]                  POST         Creating new resource
// [HttpPut("{id}")]           PUT          Updating existing resource
// [HttpDelete("{id}")].       DELETE       Deleting resource

// Return types
// Method                                 Why
// Ok(result)                             200 —  success with data
// CreatedAtAction(...)                   201 — resource created successfully
// BadRequest(...)                        400 —  invalid request
// NoContent()                            204 —  success but nothing to return

// [FromBody]
// csharppublic async Task<IActionResult> Create([FromBody] CreateTaskCommand command)
// Tells .NET — "read this from the HTTP request body as JSON". When Angular sends a POST request
//  with JSON body, this maps it directly to CreateTaskCommand.


///
/// 
/// Great question! Let me explain simply.

// ---

// ## What `CreatedAtAction` does

// When you create a new resource, the HTTP standard says:
// - Return status `201 Created` (not 200)
// - Also tell the client **where they can find the newly created resource**

// `CreatedAtAction` does both in one line.

// ---

// ## Breaking it down

// ```csharp
// return CreatedAtAction(nameof(GetAll), new { id = result.Id }, result);
// ```

// It has 3 parts:

// **Part 1 — `nameof(GetAll)`**
// The name of the action where the created resource can be fetched.
// ```csharp
// nameof(GetAll) // = "GetAll"
// ```
// This tells the client — *"you can find your new task by calling the GetAll endpoint"*.

// `nameof()` is used instead of hardcoding the string `"GetAll"` — if you rename the method later, 
//`nameof` updates automatically. Hardcoded strings don't.

// ---

// **Part 2 — `new { id = result.Id }`**
// The route parameters needed to find the resource.
// ```csharp
// new { id = result.Id } // = { id: 5 }
// ```
// This generates a `Location` header in the HTTP response:
// ```
// Location: https://yourapi.com/api/v1/tasks?id=5
// ```
// The client can use this URL to fetch the newly created task.

// ---

// **Part 3 — `result`**
// The actual data to return in the response body — the newly created `TaskDto`.

// ---

// ## What the full HTTP response looks like

// ```
// HTTP/1.1 201 Created
// Location: https://yourapi.com/api/v1/tasks?id=5
// Content-Type: application/json

// {
//     "id": 5,
//     "title": "Buy groceries",
//     "status": "Todo",
//     "createdAt": "2026-06-09T10:30:00Z"
// }
// ```

// ---

// ## Why not just return `Ok(result)`?

// You could — it would work. But:

// | `Ok(result)` | `CreatedAtAction(...)` |
// |---|---|
// | Returns 200 | Returns 201 |
// | No Location header | Includes Location header |
// | Generic success | Semantically correct for creation |

// `201 Created` is the correct HTTP status for a POST that creates a resource. 
//Following HTTP standards makes your API predictable for any client consuming it 
//— Angular, mobile, Postman, anything.

// ---
//----------------------Question-----where is get all here in this URL
///https://yourapi.com/api/v1/tasks?id=5-------------------------------------//
/// 
/// You're right to question that! `GetAll` is not literally in the URL.

// ---

// ## Here's what actually happens

// `nameof(GetAll)` doesn't put "GetAll" in the URL. It tells .NET — *"use the route 
//of the GetAll action to build the URL"*.

// The route of `GetAll` is:
// ```
// [Route("api/v1/[controller]")]  → api/v1/tasks
// [HttpGet]                        → GET method
// ```

// So .NET builds the URL from that route:
// ```
// https://yourapi.com/api/v1/tasks
// ```

// Then appends the id:
// ```
// https://yourapi.com/api/v1/tasks?id=5
// ```

// ---

// ## Think of it like this

// ```csharp
// nameof(GetAll) // doesn't mean "put GetAll in URL"
//                // means "find the URL of GetAll action and use that"
// ```

// It's like saying:
// > *"Tell the client they can find their new task at the same address as the GetAll endpoint"*

// ---

// ## Visual picture

// ```
// POST /api/v1/tasks          ← client creates a task
//         ↓
// 201 Created
// Location: /api/v1/tasks     ← "you can find it here" (GetAll's route)
// Body: { id: 5, title: ... } ← the created task data
// ```

// `GetAll` is just used to **look up the route** — it never appears in the URL itself.

// ---

/// 
/// 
/// 
/// 
/// 
/// 
/// 

/// 