namespace WfmCompliance.Web.Domain;

public class Store { public int StoreId {get;set;} public string Name {get;set;} = ""; public string Region {get;set;} = "";
    public List<Employee> Employees {get;set;} = new(); public List<TaskSchedule> TaskSchedules {get;set;} = new(); }
public class Employee { public int EmployeeId {get;set;} public int StoreId {get;set;} public string Name {get;set;} = "";
    public string Role {get;set;} = "Colleague"; public Store Store {get;set;} = null!; }
public class TaskType { public int TaskTypeId {get;set;} public string Name {get;set;} = ""; public string Category {get;set;} = "";
    public bool IsMandatory {get;set;} = true; public List<TaskSchedule> Schedules {get;set;} = new(); }
public class TaskSchedule { public int TaskScheduleId {get;set;} public int StoreId {get;set;} public int TaskTypeId {get;set;}
    public DateOnly DueDate {get;set;} public TimeOnly DueByTime {get;set;} public Store Store {get;set;} = null!;
    public TaskType TaskType {get;set;} = null!; public TaskCompletion? Completion {get;set;} }
public class TaskCompletion { public int TaskCompletionId {get;set;} public int TaskScheduleId {get;set;}
    public int CompletedByEmployeeId {get;set;} public DateTime CompletedAtUtc {get;set;} public string? Notes {get;set;}
    public bool IsCompliant {get;set;} = true; public TaskSchedule TaskSchedule {get;set;} = null!; public Employee? CompletedBy {get;set;} }
