using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using TaskScheduler.Models;

namespace TaskScheduler
{
    public class McpServer
    {
        private readonly List<Models.Task> _tasks = new();
        private readonly string _dataFile = "tasks.json";

        public McpServer()
        {
            LoadTasks();
        }

        public string AddTask(string name, string description, DateTime scheduledTime, TaskPriority priority = TaskPriority.Medium)
        {
            var task = new Models.Task
            {
                Name = name,
                Description = description,
                ScheduledTime = scheduledTime,
                Priority = priority
            };

            _tasks.Add(task);
            SaveTasks();
            return $"Tarefa '{name}' agendada para {scheduledTime:dd/MM/yyyy HH:mm}";
        }

        public string ListTasks()
        {
            if (!_tasks.Any())
                return "Nenhuma tarefa agendada.";

            var result = "";
            foreach (var task in _tasks.OrderBy(t => t.ScheduledTime))
            {
                var status = task.IsCompleted ? "✅" : "⏰";
                var priority = task.Priority switch
                {
                    TaskPriority.High => "🔴 Alta",
                    TaskPriority.Medium => "🟡 Média", 
                    TaskPriority.Low => "🟢 Baixa",
                    _ => "🟡 Média"
                };
                
                result += $"{status} [{task.Id[..8]}] {task.Name}\n";
                result += $"   📅 {task.ScheduledTime:dd/MM/yyyy HH:mm} | {priority}\n";
                result += $"   📝 {task.Description}\n\n";
            }
            return result;
        }

        public string CompleteTask(string taskId)
        {
            var task = _tasks.FirstOrDefault(t => t.Id.StartsWith(taskId));
            if (task == null)
                return "Tarefa não encontrada.";

            task.IsCompleted = true;
            SaveTasks();
            return $"Tarefa '{task.Name}' marcada como concluída.";
        }

        public string GetPendingTasks()
        {
            var pending = _tasks.Where(t => !t.IsCompleted && t.ScheduledTime <= DateTime.Now).ToList();
            if (!pending.Any())
                return "Nenhuma tarefa pendente no momento.";

            var result = "Tarefas pendentes:\n";
            foreach (var task in pending.OrderBy(t => t.Priority))
            {
                result += $"• {task.Name} - Agendada para {task.ScheduledTime:dd/MM/yyyy HH:mm}\n";
            }
            return result;
        }

        public string DeleteTask(string taskId)
        {
            var task = _tasks.FirstOrDefault(t => t.Id.StartsWith(taskId));
            if (task == null)
                return "Tarefa não encontrada.";

            _tasks.Remove(task);
            SaveTasks();
            return $"Tarefa '{task.Name}' excluída com sucesso.";
        }

        private void LoadTasks()
        {
            if (File.Exists(_dataFile))
            {
                var json = File.ReadAllText(_dataFile);
                var tasks = JsonSerializer.Deserialize<List<Models.Task>>(json);
                if (tasks != null)
                    _tasks.AddRange(tasks);
            }
        }

        private void SaveTasks()
        {
            var json = JsonSerializer.Serialize(_tasks, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_dataFile, json);
        }
    }
}
