using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.Entity;
using System.Linq;
using Bps.Api.Application.Tasks;
using Bps.Api.Domain.Entities;

namespace Bps.Api.Infrastructure.Persistence
{
    public class TaskRepository : ITaskRepository
    {
        private static readonly List<TaskItem> SampleTasks = new List<TaskItem>
        {
            new TaskItem { Id = 1, Title = "Review intake queue", Description = "Validate new requests.", IsComplete = false, CreatedAt = DateTime.UtcNow },
            new TaskItem { Id = 2, Title = "Prepare weekly report", Description = "Summarize completed work.", IsComplete = true, CreatedAt = DateTime.UtcNow }
        };

        private readonly bool _useDatabase;

        public TaskRepository()
        {
            bool enabled;
            _useDatabase = bool.TryParse(ConfigurationManager.AppSettings["UseDatabase"], out enabled) && enabled;
        }

        public IEnumerable<TaskItem> GetAll()
        {
            if (_useDatabase)
            {
                using (var context = new BpsDbContext())
                    return context.Tasks.OrderBy(task => task.Id).AsNoTracking().ToList();
            }
            return SampleTasks;
        }

        public TaskItem Get(int id)
        {
            if (_useDatabase)
            {
                using (var context = new BpsDbContext())
                {
                    return context.Tasks.AsNoTracking().FirstOrDefault(task => task.Id == id);
                }
            }
            return GetAll().FirstOrDefault(task => task.Id == id);
        }

        public TaskItem Create(TaskInput input)
        {
            if (_useDatabase)
            {
                using (var context = new BpsDbContext())
                {
                    var newTask = new TaskItem { Title = input.Title, Description = input.Description, IsComplete = input.IsComplete, CreatedAt = DateTime.UtcNow };
                    context.Tasks.Add(newTask);
                    context.SaveChanges();
                    return newTask;
                }
            }

            var task = new TaskItem
            {
                Id = SampleTasks.Count == 0 ? 1 : SampleTasks.Max(item => item.Id) + 1,
                Title = input.Title,
                Description = input.Description,
                IsComplete = input.IsComplete,
                CreatedAt = DateTime.UtcNow
            };
            SampleTasks.Add(task);
            return task;
        }

        public bool Update(int id, TaskInput input)
        {
            if (_useDatabase)
            {
                using (var context = new BpsDbContext())
                {
                    var existingTask = context.Tasks.Find(id);
                    if (existingTask == null) return false;
                    existingTask.Title = input.Title;
                    existingTask.Description = input.Description;
                    existingTask.IsComplete = input.IsComplete;
                    context.SaveChanges();
                    return true;
                }
            }

            var task = Get(id);
            if (task == null) return false;
            task.Title = input.Title;
            task.Description = input.Description;
            task.IsComplete = input.IsComplete;
            return true;
        }

        public bool Delete(int id)
        {
            if (_useDatabase)
            {
                using (var context = new BpsDbContext())
                {
                    var existingTask = context.Tasks.Find(id);
                    if (existingTask == null) return false;
                    context.Tasks.Remove(existingTask);
                    context.SaveChanges();
                    return true;
                }
            }

            var task = Get(id);
            return task != null && SampleTasks.Remove(task);
        }

    }
}
