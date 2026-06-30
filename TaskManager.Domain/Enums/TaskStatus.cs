namespace TaskManager.Domain.Enums;

public enum TaskStatus
{
    Todo = 1,
    InProgress = 2,
    Done = 3,
    Cancelled = 4
}

// Why does this file live in Domain?
// Because TaskStatus is a pure business concept. It has no database code, no HTTP code, no framework 
//dependency. It's just a rule — "a task can only be in one of these 4 states". 
// That's exactly what Domain is for.