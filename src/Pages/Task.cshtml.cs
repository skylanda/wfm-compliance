using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using WfmCompliance.Web.Data;
using WfmCompliance.Web.Domain;

namespace WfmCompliance.Web.Pages;

public class TasksModel : PageModel
{
    private readonly AppDbContext _db;
    public TasksModel(AppDbContext db) => _db = db;

    [BindProperty(SupportsGet = true)]
    public int? StoreId { get; set; }

    [BindProperty(SupportsGet = true)]
    public int? TaskTypeId { get; set; }

    [BindProperty(SupportsGet = true)]
    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow.Date);

    public List<SelectListItem> Stores { get; private set; } = new();
    public List<SelectListItem> TaskTypes { get; private set; } = new();
    public List<TaskRow> Rows { get; private set; } = new();

    public class TaskRow
    {
        public int ScheduleId { get; set; }
        public string StoreName { get; set; } = "";
        public string TaskName { get; set; } = "";
        public TimeOnly DueBy { get; set; }
        public bool IsCompleted { get; set; }
        public DateTime? CompletedAtUtc { get; set; }
    }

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

    // POST: mark a schedule as complete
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
