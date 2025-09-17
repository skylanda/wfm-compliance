using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WfmCompliance.Web.Data;
using WfmCompliance.Web.Domain;

namespace WfmCompliance.Web.Pages;

/// <summary>
/// Tasks page that lists scheduled tasks for a selected date, with filters and a complete action.
/// </summary>
public class TasksModel : PageModel
{
    private readonly AppDbContext _db;
    public TasksModel(AppDbContext db) => _db = db;

    /// <summary>Optional filter: restrict to a specific store.</summary>
    [BindProperty(SupportsGet = true)]
    public int? StoreId { get; set; }

    /// <summary>Optional filter: restrict to a specific task type.</summary>
    [BindProperty(SupportsGet = true)]
    public int? TaskTypeId { get; set; }

    /// <summary>Date to show schedules for. Defaults to today (UTC).</summary>
    [BindProperty(SupportsGet = true)]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow.Date);

    /// <summary>Dropdown options for stores.</summary>
    public List<SelectListItem> Stores { get; private set; } = new();

    /// <summary>Dropdown options for task types.</summary>
    public List<SelectListItem> TaskTypes { get; private set; } = new();

    /// <summary>Rows to render in the table.</summary>
    public List<TaskRow> Rows { get; private set; } = new();

    /// <summary>
    /// View model for a single row in the tasks table.
    /// </summary>
    public class TaskRow
    {
        /// <summary>Identifier of the schedule row.</summary>
        public int ScheduleId { get; set; }
        /// <summary>Name of the store.</summary>
        public string StoreName { get; set; } = "";
        /// <summary>Name of the task type.</summary>
        public string TaskName { get; set; } = "";
        /// <summary>Due by time in local display format.</summary>
        public TimeOnly DueBy { get; set; }
        /// <summary>Whether the task has a completion record.</summary>
        public bool IsCompleted { get; set; }
        /// <summary>Completion timestamp (UTC) if completed.</summary>
        public DateTime? CompletedAtUtc { get; set; }
    }

    /// <summary>
    /// GET: load filters and rows for the selected date and filters.
    /// </summary>
    public async Task OnGetAsync()
    {
        await LoadFilters();
        await LoadRows();
    }

    private async Task LoadFilters()
    {
        Stores = await _db.Stores
            .OrderBy(s => s.Name)
            .Select(s => new SelectListItem { Value = s.StoreId.ToString(), Text = s.Name })
            .ToListAsync();

        TaskTypes = await _db.TaskTypes
            .OrderBy(t => t.Name)
            .Select(t => new SelectListItem { Value = t.TaskTypeId.ToString(), Text = t.Name })
            .ToListAsync();
    }

    private async Task LoadRows()
    {
        var q = _db.TaskSchedules
            .Include(s => s.Store)
            .Include(s => s.TaskType)
            .Where(s => s.DueDate == Date);

        if (StoreId.HasValue)   q = q.Where(s => s.StoreId == StoreId.Value);
        if (TaskTypeId.HasValue) q = q.Where(s => s.TaskTypeId == TaskTypeId.Value);

        var schedules = await q
            .OrderBy(s => s.Store!.Name)
            .ThenBy(s => s.TaskType!.Name)
            .ThenBy(s => s.DueByTime)
            .ToListAsync();

        var ids = schedules.Select(s => s.TaskScheduleId).ToList();

        var completions = await _db.TaskCompletions
            .Where(c => ids.Contains(c.TaskScheduleId))
            .ToDictionaryAsync(c => c.TaskScheduleId, c => c);

        Rows = schedules.Select(s =>
        {
            completions.TryGetValue(s.TaskScheduleId, out var c);
            return new TaskRow
            {
                ScheduleId = s.TaskScheduleId,
                StoreName = s.Store!.Name,
                TaskName = s.TaskType!.Name,
                DueBy = s.DueByTime,
                IsCompleted = c != null,
                CompletedAtUtc = c?.CompletedAtUtc
            };
        }).ToList();
    }

    /// <summary>
    /// POST: marks a schedule as completed (idempotent), then redirects back preserving the filters.
    /// </summary>
    public async Task<IActionResult> OnPostCompleteAsync(int scheduleId)
    {
        var routeValues = new { StoreId, TaskTypeId, Date };

        // already completed? nothing to do
        if (await _db.TaskCompletions.AnyAsync(c => c.TaskScheduleId == scheduleId))
            return RedirectToPage(null, routeValues);

        var sched = await _db.TaskSchedules.FirstOrDefaultAsync(s => s.TaskScheduleId == scheduleId);
        if (sched is null) return RedirectToPage(null, routeValues);

        // pick any employee for that store to attribute completion
        var empId = await _db.Employees
            .Where(e => e.StoreId == sched.StoreId)
            .Select(e => e.EmployeeId)
            .FirstAsync();

        _db.TaskCompletions.Add(new TaskCompletion
        {
            TaskScheduleId = sched.TaskScheduleId,
            CompletedByEmployeeId = empId,
            CompletedAtUtc = DateTime.UtcNow,
            IsCompliant = true
        });

        await _db.SaveChangesAsync();
        TempData["Flash"] = "Marked complete.";
        return RedirectToPage(null, routeValues);
    }
}
