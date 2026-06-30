using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using FluentValidation;
using FluentValidation.AspNetCore;
using TaskManager.Infrastructure.Persistence;
using TaskManager.Infrastructure.Persistence.Repositories;
using TaskManager.Application.Common.Interfaces;
using TaskManager.API.Middleware;
using TaskManager.Application.Features.Tasks.Commands.CreateTask;



var builder = WebApplication.CreateBuilder(args);

var appSettingsPath = Path.Combine(Directory.GetCurrentDirectory(), "TaskManager.API", "appsettings.json");
if (!File.Exists(appSettingsPath))
{
    appSettingsPath = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
}

builder.Configuration
    .SetBasePath(Path.GetDirectoryName(appSettingsPath)!)
    .AddJsonFile(Path.GetFileName(appSettingsPath), optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

//1.Database
const string fallbackConnectionString = "Server=localhost,1433;Database=TaskManagerDb;User Id=sa;Password=abc@1234;TrustServerCertificate=True;";
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? builder.Configuration.GetConnectionString("Default connection")
    ?? fallbackConnectionString;

builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlServer(connectionString));

//2.Repository
builder.Services.AddScoped<ITaskRepository, TaskRepository>();

//3.Mediator
builder.Services.AddMediatR(cfg =>
cfg.RegisterServicesFromAssembly(typeof(CreateTaskCommand).Assembly));

//4.Fludent validation
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<CreateTaskCommandValidator>();

//5.JWT Authentication
const string fallbackJwtKey = "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";
var jwtKey = builder.Configuration["Jwt:Key"]
    ?? builder.Configuration["JWT:Key"]
    ?? fallbackJwtKey;


builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };

    });

builder.Services.AddAuthorization();

//6.Swagger
builder.Services.AddOpenApi();

builder.Services.AddControllers();

//7.CORS

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAngular", policy =>
    {
        policy.WithOrigins("http://localhost:4200")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

//Middleware pipleline
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseCors("AllowAngular");
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.MapGet("/health", () => new
{
    status = "Healthy",
    timestamp =
DateTime.UtcNow
});

app.Run();

// -----------------------What every section does---------------------------------------------

// builder.Services is the DI container — this is where you register everything.

// Section 1 — Database
// builder.Services.AddDbContext<AppDbContext>(options =>
//     options.UseSqlServer(connectionString));
// Registers AppDbContext with the connection string from appsettings.json. Every time 
// something needs AppDbContext, .NET creates one automatically.

// Section 2 — Repository
// csharpbuilder.Services.AddScoped<ITaskRepository, TaskRepository>();
// This is the most important DI registration. It tells .NET:
// "When anyone asks for ITaskRepository → give them TaskRepository"
// This is why handlers use ITaskRepository — .NET knows to inject TaskRepository automatically.
// AddScoped means one instance per HTTP request — created when request starts, 
// disposed when request ends.

// Section 3 — MediatR
// csharpbuilder.Services.AddMediatR(cfg =>
// cfg.RegisterServicesFromAssembly(typeof(CreateTaskCommand).Assembly));
// Scans the Application assembly and automatically registers all Handlers. You don't r
// egister each handler manually — MediatR finds them all.

// question: we have written only type of createtaskcommond but there are other updatetaskcommand

// The key word is .Assembly
// csharptypeof(CreateTaskCommand).Assembly
// This is two things combined:
// typeof(CreateTaskCommand)

// Get the type information of CreateTaskCommand.
// .Assembly

// Get the entire DLL (assembly) that this type lives in.

// Think of it like this
// CreateTaskCommand lives in TaskManager.Application project.
// So typeof(CreateTaskCommand).Assembly means:
// "Give me the TaskManager.Application.dll"
// Once MediatR has that entire DLL — it scans EVERYTHING inside it:
// TaskManager.Application.dll
//     ├── GetAllTasksQueryHandler      ← found ✅
//     ├── CreateTaskCommandHandler     ← found ✅
//     ├── UpdateTaskCommandHandler     ← found ✅
//     └── DeleteTaskCommandHandler     ← found ✅

// We could have used any class from Application layer
// These would all work exactly the same:
// csharp// All of these point to the same Assembly
// typeof(CreateTaskCommand).Assembly
// typeof(GetAllTasksQuery).Assembly
// typeof(UpdateTaskCommand).Assembly
// typeof(DeleteTaskCommand).Assembly
// typeof(TaskDto).Assembly
// They all live in TaskManager.Application — so they all return the same DLL.
// We just picked CreateTaskCommand — it could have been any class from that project.

// Simple rule to remember:

// Pick ANY class from the project you want to scan. .Assembly does the rest.


// Section 4 — FluentValidation
// csharpbuilder.Services.AddFluentValidationAutoValidation();
// Automatically runs validators before handlers. If validation fails → 400 returned immediately.


// Section 5 — JWT

// Configures how incoming JWT tokens are validated:
// csharpValidateIssuer = true        // token must be from our server
// ValidateAudience = true      // token must be for our app
// ValidateLifetime = true      // token must not be expired
// ValidateIssuerSigningKey = true  // token must be signed with our secret key


// Section 6 — Swagger

// Adds JWT input to Swagger UI so you can test protected endpoints directly from the browser.
// using .net10 mapopenapi for that

// Section 7 — CORS
// csharppolicy.WithOrigins("http://localhost:4200")
// Allows Angular (running on port 4200) to call this API. 
// Without this, browsers block cross-origin requests.

// What is CORS and why does it exist?
// Imagine you're in a bank. A random stranger walks up to 
// YOUR account and tries to withdraw money on your behalf. 
// The bank says NO — only YOU can do transactions on your account.
// Browsers work the same way. This protection is called CORS — Cross Origin Resource Sharing.

// What is an Origin?
// An origin is a combination of protocol + domain + port:
// http://localhost:4200   ← Angular app (origin 1)
// http://localhost:5000   ← Your .NET API (origin 2)
// These are TWO different origins — different port numbers make them different.

// The problem without CORS
// Angular runs on  → http://localhost:4200
// API runs on      → http://localhost:5000

// Angular tries to call API
//         ↓
// Browser says: "STOP — these are different origins!
//                I won't allow this unless the API 
//                explicitly says it's okay."
//         ↓
// Request is BLOCKED by the browser
// This happens even though both are running on YOUR machine. 
// The browser doesn't care — different ports = different origins = blocked.

// What our CORS code does
// csharpbuilder.Services.AddCors(options =>
// {
//     options.AddPolicy("AllowAngular", policy =>
//         policy.WithOrigins("http://localhost:4200")
//               .AllowAnyHeader()
//               .AllowAnyMethod());
// });
// We're creating a CORS policy called "AllowAngular" that says:
// .WithOrigins("http://localhost:4200")

// Only allow requests from Angular's address. Any other origin is still blocked.
// .AllowAnyHeader()

// Allow any HTTP header — including Authorization header which carries our JWT token. 
// Without this, the JWT token would be blocked.
// .AllowAnyMethod()

// Allow GET, POST, PUT, DELETE — all HTTP methods. Without this only GET would work.

// How it works in the pipeline
// csharpapp.UseCors("AllowAngular");
// This applies the policy to every request:
// Angular sends request to API
//         ↓
// CORS middleware checks — is this from localhost:4200?
//         ↓
// YES → adds special headers to response → browser allows it ✅
// NO  → browser blocks it ❌

// What those special headers look like
// When CORS allows a request, .NET adds this to the response:
// Access-Control-Allow-Origin: http://localhost:4200
// Access-Control-Allow-Methods: GET, POST, PUT, DELETE
// Access-Control-Allow-Headers: Authorization, Content-Type
// The browser sees these headers and says — "okay the API gave permission, I'll allow this".

// Simple analogy summary
// Think of CORS like a VIP guest list at a party:
// Party (API) has a guest list (CORS policy)

// Guest arrives (request from Angular)
//         ↓
// Bouncer checks the list
//         ↓
// localhost:4200 is on the list → allowed in ✅
// someotherdomain.com not on list → turned away ❌

// When we deploy to Azure later — we'll add the real Azure URL to this list instead of localhost.



// 8.app.UseMiddleware<ExceptionHandlingMiddleware>();
// how does this one line make sure all exceptions are caught...I mean how where is the flow



// Great question! Let me trace the exact flow step by step.

// ---

// ## First — understand the middleware pipeline visually

// When you write this in `Program.cs`:
// ```csharp
// app.UseMiddleware<ExceptionHandlingMiddleware>();
// app.UseAuthentication();
// app.UseAuthorization();
// app.MapControllers();
// ```

// .NET builds a pipeline that looks like this:
// ```
// HTTP Request
//       ↓
// ExceptionHandlingMiddleware   ← registered first = outermost layer
//       ↓
// Authentication
//       ↓
// Authorization
//       ↓
// Controller → Handler → Repository → Database
// ```

// ---

// ## The key insight — OUTERMOST layer catches everything inside it

// Because `ExceptionHandlingMiddleware` is registered FIRST — it wraps everything else inside its
//  try/catch:

// ```csharp
// public async Task InvokeAsync(HttpContext context)
// {
//     try
//     {
//         await _next(context);  // ← THIS runs everything below it
//                                // Authentication
//                                // Authorization  
//                                // Controller
//                                // MediatR Handler
//                                // Repository
//                                // ALL of it runs inside this try
//     }
//     catch (Exception ex)      // ← catches ANY exception from ANY of those layers
//     {
//         await HandleExceptionAsync(context, ex);
//     }
// }
// ```

// ---

// ## Real flow when exception happens

// Let's say someone tries to get a task with ID 999 which doesn't exist.

// ```
// Request: GET /api/v1/tasks/999
//          ↓
// ExceptionHandlingMiddleware
//     try {
//          ↓
//     Authentication passes ✅
//          ↓
//     Authorization passes ✅
//          ↓
//     TasksController.GetById(999)
//          ↓
//     mediator.Send(new GetTaskByIdQuery(999))
//          ↓
//     GetTaskByIdQueryHandler
//          ↓
//     _repository.GetByIdAsync(999)
//          ↓
//     returns null
//          ↓
//     ?? throw new KeyNotFoundException("Task 999 not found")
//          ↓
//     💥 EXCEPTION THROWN HERE
//          ↓
//     bubbles up through Handler
//          ↓
//     bubbles up through Controller
//          ↓
//     bubbles up through Authorization
//          ↓
//     bubbles up through Authentication
//          ↓
//     } catch (Exception ex) ← CAUGHT HERE by our middleware
//          ↓
//     HandleExceptionAsync()
//          ↓
//     returns clean JSON response:
//     {
//         "statusCode": 404,
//         "message": "Task 999 not found",
//         "timestamp": "..."
//     }
// ```

// ---

// ## Why exceptions bubble up

// In C#, when an exception is thrown and nobody catches it locally — it travels UP the call stack 
// automatically until something catches it.

// ```
// Repository throws → nobody catches it there
//         ↓ bubbles up
// Handler gets it → nobody catches it there
//         ↓ bubbles up
// Controller gets it → nobody catches it there
//         ↓ bubbles up
// Middleware try/catch → CAUGHT ✅
// ```

// Think of it like a hot potato:
// ```
// Repository 🥔 "I don't want this, throwing up"
// Handler    🥔 "I don't want this either, throwing up"
// Controller 🥔 "Not my job, throwing up"
// Middleware 🧤 "I've got gloves, I'll handle this"
// ```

// ---

// ## What happens WITHOUT the middleware

// Without it — exception reaches .NET's default handler which returns an ugly HTML error page:
// ```html
// <html>
// <body>
// System.Collections.Generic.KeyNotFoundException: Task 999 not found
//    at TaskManager.Application.Features...
//    at MediatR.Pipeline...
//    at Microsoft.AspNetCore...
//    <!-- full stack trace exposed to client 😱 -->
// </body>
// </html>
// ```

// This is bad because:
// - Exposes your internal code structure to the client
// - Returns HTML instead of JSON — Angular can't parse it
// - Reveals sensitive implementation details

// With our middleware — clean predictable JSON every time. ✅

// ---

// ## One line summary

//  `app.UseMiddleware<ExceptionHandlingMiddleware>()` wraps the ENTIRE pipeline in a try/catch
//  because it's registered first — so any exception thrown anywhere bubbles up and gets caught in 
//  one place.



// ExceptionHandlingMiddleware
// ┌─────────────────────────────────────┐
// │  try {                              │
// │      Authentication                 │
// │      Authorization                  │
// │      ┌──────────────────────────┐   │
// │      │  TasksController         │   │
// │      │  ┌────────────────────┐  │   │
// │      │  │  Handler           │  │   │
// │      │  │  ┌──────────────┐  │  │   │
// │      │  │  │  Repository  │  │  │   │
// │      │  │  │  SQL Server  │  │  │   │
// │      │  │  └──────────────┘  │  │   │
// │      │  └────────────────────┘  │   │
// │      └──────────────────────────┘   │
// │  } catch (Exception ex) {           │
// │      return clean JSON error        │
// │  }                                  │
// └─────────────────────────────────────┘

// 9.Middleware Pipeline order — this matters!


// csharpapp.UseMiddleware<ExceptionHandlingMiddleware>(); // 1. catch all errors
// app.UseSwagger();                                 // 2. swagger docs
// app.UseHttpsRedirection();                        // 3. force HTTPS
// app.UseCors("AllowAngular");                      // 4. allow Angular
// app.UseAuthentication();                          // 5. who are you?
// app.UseAuthorization();                           // 6. what can you do?
// app.MapControllers();                             // 7. route to controller
// Authentication always before Authorization — you must know WHO someone 
// is before checking WHAT they can do.

// Question-->why are all these above steps needed even if they are configured already.

// Really good question! Let me explain the difference between **configuring** and **using**.

// ---

// ## Two separate steps in .NET

// There are always two steps:

// ```
// Step 1 — REGISTER (builder.Services)
// "Here are the tools I want to use"

// Step 2 — USE (app.Use...)
// "Now actually plug them into the pipeline"
// ```

// ---

// ## Real life analogy — Installing vs Turning On

// Think of your home appliances:

// ```
// REGISTER = buying and installing the appliance
// USE      = actually plugging it in and turning it on
// ```

// ```
// You buy a water filter and install it under the sink
//         ↓
// But you don't connect the pipes yet
//         ↓
// Water still flows WITHOUT going through the filter
//         ↓
// You must connect the pipes to make it work
// ```

// Same in .NET:

// ```csharp
// // REGISTER — bought the appliance, installed it
// builder.Services.AddAuthentication(...);

// // USE — connected the pipes, turned it on
// app.UseAuthentication();
// ```

// Without `app.UseAuthentication()` — JWT validation never runs. Every request goes 
// straight to the controller, token or no token.

// ---

// ## Each line explained this way

// **`app.UseSwagger()`**
// ```
// builder.Services.AddSwaggerGen()  → installed Swagger
// app.UseSwagger()                  → turned it on, now /swagger endpoint exists
// ```

// **`app.UseHttpsRedirection()`**
// ```
// No registration needed
// app.UseHttpsRedirection()  → any http:// request gets redirected to https://
// ```

// **`app.UseCors("AllowAngular")`**
// ```
// builder.Services.AddCors()   → defined the guest list
// app.UseCors("AllowAngular")  → bouncer is now standing at the door checking it
// ```

// **`app.UseAuthentication()`**
// ```
// builder.Services.AddAuthentication()  → taught .NET what JWT is
// app.UseAuthentication()               → now actually reads and validates token on every request
// ```

// **`app.UseAuthorization()`**
// ```
// builder.Services.AddAuthorization()  → defined what [Authorize] means
// app.UseAuthorization()               → now actually checks [Authorize] on every request
// ```

// **`app.MapControllers()`**
// ```
// builder.Services.AddControllers()  → registered controllers as services
// app.MapControllers()               → now actually maps URLs to controller methods
// ```

// ---

// ## What happens if you skip a `Use` step

// ```csharp
// // You registered JWT but forgot app.UseAuthentication()

// Request comes in with JWT token
//         ↓
// Pipeline runs
//         ↓
// Authentication step — SKIPPED (not in pipeline)
//         ↓
// [Authorize] on controller — checks if user is authenticated
//         ↓
// User is not authenticated (token was never read!)
//         ↓
// 401 Unauthorized on EVERY request even with valid token
// ```

// ---

// ## Summary in one picture

// ```
// builder.Services.Add...()   →   Puts tool in the toolbox
// app.Use...()                →   Actually picks up the tool and uses it
// ```

// Both steps are always needed. One without the other does nothing.
