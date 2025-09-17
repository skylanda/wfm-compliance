using Microsoft.EntityFrameworkCore;
using WfmCompliance.Web.Data;
using WfmCompliance.Web.Domain;

namespace WfmCompliance.Web.Services;

/// <summary>
/// Seeds the database with demo data for development/testing:
/// - Creates sample stores and employees
/// - Adds common task types
/// - Generates 7 days of task schedules per store and ~80% completion rate
/// </summary>
public class SeedingService(AppDbContext db)
{
    /// <summary>
    /// Ensures the database has initial data. No-ops if stores already exist.
    /// </summary>
    public async Task EnsureSeedAsync()
    {
        // If any stores exist, assume DB already seeded
        if (await db.Stores.AnyAsync()) return;

        // 1) Stores
        var stores = new[]
        {
            new Store { Name = "Cardiff",             Region = "Wales"   },
            new Store { Name = "London Waterloo",     Region = "London"  },
            new Store { Name = "Manchester Arndale",  Region = "North"   },
            new Store { Name = "Dublin City",         Region = "Ireland" }
        };
        db.Stores.AddRange(stores);
        await db.SaveChangesAsync(); // get StoreIds

        // 2) Employees (at least one per store so FK works)
        var emps = new List<Employee>();
        foreach (var s in stores)
        {
            emps.Add(new Employee { StoreId = s.StoreId, Name = $"{s.Name} Manager",  Role = "Manager"  });
            emps.Add(new Employee { StoreId = s.StoreId, Name = $"{s.Name} Colleague", Role = "Colleague" });
        }
        db.Employees.AddRange(emps);
        await db.SaveChangesAsync(); // get EmployeeIds

        // 3) Task types
        var tasks = new[]
        {
            new TaskType { Name = "Opening checks",     Category = "Ops"      },
            new TaskType { Name = "H&S inspection",     Category = "Safety"   },
            new TaskType { Name = "Cash office balance",Category = "Finance"  },
            new TaskType { Name = "Stock spot-check",   Category = "Inventory"},
            new TaskType { Name = "Fire exits clear",   Category = "Safety"   }
        };
        db.TaskTypes.AddRange(tasks);
        await db.SaveChangesAsync(); // get TaskTypeIds

        // 4) Create 7 days of schedules per store/task, and ~80% completions
        var rnd   = new Random();
        var start = DateOnly.FromDateTime(DateTime.UtcNow.Date.AddDays(-6));

        foreach (var s in stores)
        {
            var empsForStore = emps.Where(e => e.StoreId == s.StoreId).ToList();

            foreach (var d in Enumerable.Range(0, 7).Select(i => start.AddDays(i)))
            foreach (var t in tasks)
            {
                var sched = new TaskSchedule
                {
                    StoreId   = s.StoreId,
                    TaskTypeId= t.TaskTypeId,
                    DueDate   = d,
                    DueByTime = new TimeOnly(12, 0)
                };
                db.TaskSchedules.Add(sched);

                // 80% completed
                if (rnd.NextDouble() < 0.8)
                {
                    var by = empsForStore[rnd.Next(empsForStore.Count)];
                    db.TaskCompletions.Add(new TaskCompletion
                    {
                        TaskScheduleId         = 0,        // EF will set this from sched
                        TaskSchedule           = sched,    // link via navigation
                        CompletedByEmployeeId  = by.EmployeeId,
                        CompletedAtUtc         = DateTime.UtcNow.AddMinutes(-rnd.Next(60, 360)),
                        Notes                  = rnd.NextDouble() < 0.2 ? "Delay due to delivery" : null,
                        IsCompliant            = true
                    });
                }
            }
        }

        await db.SaveChangesAsync();
    }
}
