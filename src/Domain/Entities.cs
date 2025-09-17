namespace WfmCompliance.Web.Domain;

/// <summary>
/// A retail location within the organization.
/// </summary>
public class Store
{
    /// <summary>Primary key.</summary>
    public int StoreId { get; set; }

    /// <summary>Human-readable store name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Geographical region the store belongs to.</summary>
    public string Region { get; set; } = "";

    /// <summary>Employees assigned to this store.</summary>
    public List<Employee> Employees { get; set; } = new();

    /// <summary>Scheduled tasks associated with this store.</summary>
    public List<TaskSchedule> TaskSchedules { get; set; } = new();
}

/// <summary>
/// A person working for a store (manager or colleague).
/// </summary>
public class Employee
{
    /// <summary>Primary key.</summary>
    public int EmployeeId { get; set; }

    /// <summary>Foreign key to <see cref="Store"/>.</summary>
    public int StoreId { get; set; }

    /// <summary>Employee display name.</summary>
    public string Name { get; set; } = "";

    /// <summary>Role at the store (e.g., Manager, Colleague).</summary>
    public string Role { get; set; } = "Colleague";

    /// <summary>Navigation to the owning store.</summary>
    public Store Store { get; set; } = null!;
}

/// <summary>
/// Definition of a task type that can be scheduled (e.g., H&S inspection).
/// </summary>
public class TaskType
{
    /// <summary>Primary key.</summary>
    public int TaskTypeId { get; set; }

    /// <summary>Display name of the task.</summary>
    public string Name { get; set; } = "";

    /// <summary>Category to group similar tasks (e.g., Safety, Ops).</summary>
    public string Category { get; set; } = "";

    /// <summary>Whether completion is required for compliance metrics.</summary>
    public bool IsMandatory { get; set; } = true;

    /// <summary>Schedules that reference this task type.</summary>
    public List<TaskSchedule> Schedules { get; set; } = new();
}

/// <summary>
/// A specific scheduled instance of a task for a store on a given date.
/// </summary>
public class TaskSchedule
{
    /// <summary>Primary key.</summary>
    public int TaskScheduleId { get; set; }

    /// <summary>Foreign key to <see cref="Store"/>.</summary>
    public int StoreId { get; set; }

    /// <summary>Foreign key to <see cref="TaskType"/>.</summary>
    public int TaskTypeId { get; set; }

    /// <summary>Date the task is due.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Time of day by which the task should be completed.</summary>
    public TimeOnly DueByTime { get; set; }

    /// <summary>Navigation to store.</summary>
    public Store Store { get; set; } = null!;

    /// <summary>Navigation to task type.</summary>
    public TaskType TaskType { get; set; } = null!;

    /// <summary>Optional one-to-one completion record.</summary>
    public TaskCompletion? Completion { get; set; }
}

/// <summary>
/// Evidence that a scheduled task was completed.
/// </summary>
public class TaskCompletion
{
    /// <summary>Primary key.</summary>
    public int TaskCompletionId { get; set; }

    /// <summary>Foreign key to <see cref="TaskSchedule"/>.</summary>
    public int TaskScheduleId { get; set; }

    /// <summary>Employee who completed the task.</summary>
    public int CompletedByEmployeeId { get; set; }

    /// <summary>UTC timestamp when the task was completed.</summary>
    public DateTime CompletedAtUtc { get; set; }

    /// <summary>Optional notes added at completion time.</summary>
    public string? Notes { get; set; }

    /// <summary>Whether the completion met compliance criteria.</summary>
    public bool IsCompliant { get; set; } = true;

    /// <summary>Navigation back to the scheduled task.</summary>
    public TaskSchedule TaskSchedule { get; set; } = null!;

    /// <summary>Navigation to the employee; may be null if not loaded.</summary>
    public Employee? CompletedBy { get; set; }
}
