using System;
using System.Collections.Generic;
using System.Text;
using TaskManagerApp.Models;

namespace TaskManagerApp.Services
{
    public class TaskService
    {
        private readonly List<TaskItem> _tasks = new();
        private int _nextId = 1;

        // Initialize with sample data
        public TaskService()
        {
            AddTask("Complete .NET MAUI tutorial", "Learn MAUI and Blazor Hybrid fundamentals", "High");
            AddTask("Prepare for interview", "Review cross-platform mobile development", "High");
            AddTask("Build portfolio project", "Create task manager demo app", "Medium");
        }

        public List<TaskItem> GetAllTasks()
        {
            return _tasks.OrderByDescending(t => t.CreatedDate).ToList();
        }

        public List<TaskItem> GetPendingTasks()
        {
            return _tasks
                .Where(t => !t.IsCompleted)
                .OrderByDescending(t => t.CreatedDate)
                .ToList();
        }

        public List<TaskItem> GetCompletedTasks()
        {
            return _tasks
                .Where(t => t.IsCompleted)
                .OrderByDescending(t => t.CreatedDate)
                .ToList();
        }

        public void AddTask(string title, string description, string priority = "Medium")
        {
            if (string.IsNullOrWhiteSpace(title))
                return;

            var task = new TaskItem
            {
                Id = _nextId++,
                Title = title,
                Description = description,
                Priority = priority,
                IsCompleted = false,
                CreatedDate = DateTime.Now
            };

            _tasks.Add(task);
        }

        public void ToggleTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.IsCompleted = !task.IsCompleted;
            }
        }

        public void DeleteTask(int id)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                _tasks.Remove(task);
            }
        }

        public void UpdateTask(int id, string title, string description, string priority)
        {
            var task = _tasks.FirstOrDefault(t => t.Id == id);
            if (task != null)
            {
                task.Title = title;
                task.Description = description;
                task.Priority = priority;
            }
        }

        public int GetPendingCount() => _tasks.Count(t => !t.IsCompleted);

        public int GetCompletedCount() => _tasks.Count(t => t.IsCompleted);

        public int GetTotalCount() => _tasks.Count;
    }
}
