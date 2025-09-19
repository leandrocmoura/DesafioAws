using System;
using TaskScheduler;
using TaskScheduler.Models;

class Program
{
    static void Main(string[] args)
    {
        var scheduler = new McpServer();
        
        Console.WriteLine("=== Agendador de Tarefas MCP ===");
        
        while (true)
        {
            Console.WriteLine("\n" + new string('=', 50));
            Console.WriteLine("COMANDOS DISPONÍVEIS:");
            Console.WriteLine("• add      - Adicionar nova tarefa");
            Console.WriteLine("• list     - Listar todas as tarefas");
            Console.WriteLine("• pending  - Ver tarefas pendentes");
            Console.WriteLine("• complete - Marcar tarefa como concluída");
            Console.WriteLine("• delete   - Excluir uma tarefa");
            Console.WriteLine("• quit     - Sair do programa");
            Console.WriteLine(new string('=', 50));
            
            Console.Write("Digite um comando: ");
            Console.Out.Flush();
            var command = Console.ReadLine()?.ToLower();
            Console.WriteLine($"  → Comando inserido: '{command}'");
            
            switch (command)
            {
                case "add":
                    AddTask(scheduler);
                    break;
                case "list":
                    Console.WriteLine("\n--- TODAS AS TAREFAS ---");
                    Console.WriteLine(scheduler.ListTasks());
                    Console.WriteLine("\nPressione ENTER para continuar...");
                    Console.ReadLine();
                    break;
                case "pending":
                    Console.WriteLine("\n--- TAREFAS PENDENTES ---");
                    Console.WriteLine(scheduler.GetPendingTasks());
                    Console.WriteLine("\nPressione ENTER para continuar...");
                    Console.ReadLine();
                    break;
                case "complete":
                    CompleteTask(scheduler);
                    break;
                case "delete":
                    DeleteTask(scheduler);
                    break;
                case "quit":
                    Console.WriteLine("\n👋 Encerrando o agendador. Até logo!");
                    return;
                default:
                    Console.WriteLine("\n❌ Comando inválido! Use: add, list, pending, complete, delete ou quit");
                    break;
            }
        }
    }
    
    static void AddTask(McpServer scheduler)
    {
        Console.WriteLine("\n--- ADICIONAR NOVA TAREFA ---");
        
        Console.Write("Nome da tarefa: ");
        Console.Out.Flush();
        var name = Console.ReadLine() ?? "";
        Console.WriteLine($"  → Nome inserido: '{name}'");
        
        Console.Write("Descrição da tarefa: ");
        Console.Out.Flush();
        var description = Console.ReadLine() ?? "";
        Console.WriteLine($"  → Descrição inserida: '{description}'");
        
        Console.Write("Data e hora (formato: dd/MM/yyyy HH:mm): ");
        Console.Out.Flush();
        var dateInput = Console.ReadLine();
        Console.WriteLine($"  → Data inserida: '{dateInput}'");
        
        if (DateTime.TryParseExact(dateInput, "dd/MM/yyyy HH:mm", null, System.Globalization.DateTimeStyles.None, out var scheduledTime))
        {
            Console.Write("Prioridade [Low/Medium/High] (padrão: Medium): ");
            Console.Out.Flush();
            var priorityInput = Console.ReadLine();
            Console.WriteLine($"  → Prioridade inserida: '{priorityInput}'");
            
            var priority = Enum.TryParse<TaskPriority>(priorityInput, true, out var p) ? p : TaskPriority.Medium;
            
            var result = scheduler.AddTask(name, description, scheduledTime, priority);
            Console.WriteLine($"\n✅ {result}");
        }
        else
        {
            Console.WriteLine("\n❌ Formato de data inválido! Use: dd/MM/yyyy HH:mm (ex: 20/09/2025 14:30)");
        }
        
        Console.WriteLine("\nPressione ENTER para continuar...");
        Console.ReadLine();
    }
    
    static void CompleteTask(McpServer scheduler)
    {
        Console.WriteLine("\n--- MARCAR TAREFA COMO CONCLUÍDA ---");
        Console.WriteLine(scheduler.ListTasks());
        
        if (scheduler.ListTasks().Contains("Nenhuma tarefa"))
        {
            Console.WriteLine("❌ Não há tarefas para marcar como concluída.");
            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();
            return;
        }
        
        Console.Write("\nDigite o ID da tarefa para marcar como concluída: ");
        Console.Out.Flush();
        var taskId = Console.ReadLine() ?? "";
        Console.WriteLine($"  → ID inserido: '{taskId}'");
        
        var result = scheduler.CompleteTask(taskId);
        Console.WriteLine($"\n✅ {result}");
        
        Console.WriteLine("\nPressione ENTER para continuar...");
        Console.ReadLine();
    }
    
    static void DeleteTask(McpServer scheduler)
    {
        Console.WriteLine("\n--- EXCLUIR TAREFA ---");
        Console.WriteLine(scheduler.ListTasks());
        
        if (scheduler.ListTasks().Contains("Nenhuma tarefa"))
        {
            Console.WriteLine("❌ Não há tarefas para excluir.");
            Console.WriteLine("\nPressione ENTER para continuar...");
            Console.ReadLine();
            return;
        }
        
        Console.Write("\nDigite o ID da tarefa para excluir: ");
        Console.Out.Flush();
        var taskId = Console.ReadLine() ?? "";
        Console.WriteLine($"  → ID inserido: '{taskId}'");
        
        var result = scheduler.DeleteTask(taskId);
        Console.WriteLine($"\n🗑️ {result}");
        
        Console.WriteLine("\nPressione ENTER para continuar...");
        Console.ReadLine();
    }
}
