using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        List<string> tarefas = new List<string>();
        string? opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("=== GERENCIADOR DE TAREFAS ===");
            Console.WriteLine($"Tarefas cadastradas: {tarefas.Count}");
            Console.WriteLine("1 - Adicionar Tarefa");
            Console.WriteLine("2 - Listar Tarefas");
            Console.WriteLine("3 - Remover Tarefa");
            Console.WriteLine("4 - Sair");
            Console.Write("Escolha uma opção: ");
            opcao = Console.ReadLine();

            switch (opcao)
            {
                case "1":
                    AdicionarTarefa(tarefas);
                    break;
                case "2":
                    ListarTarefas(tarefas);
                    break;
                case "3":
                    RemoverTarefa(tarefas);
                    break;
                case "4":
                    Console.WriteLine("\nEncerrando o programa. Até logo!");
                    break;
                default:
                    Console.WriteLine("\nOpção inválida. Pressione Enter para continuar...");
                    Console.ReadKey();
                    break;
            }

        } while (opcao != "4");
    }

    static void AdicionarTarefa(List<string> tarefas)
    {
        Console.Clear();
        Console.WriteLine("=== ADICIONAR TAREFA ===");
        Console.Write("Digite o nome da tarefa: ");
        string? novaTarefa = Console.ReadLine()?.Trim();

        if (string.IsNullOrWhiteSpace(novaTarefa))
        {
            Console.WriteLine("Tarefa inválida. Pressione Enter para voltar ao menu.");
        }
        else if (tarefas.Contains(novaTarefa, StringComparer.OrdinalIgnoreCase))
        {
            Console.WriteLine("Tarefa já existe! Pressione Enter para voltar ao menu.");
        }
        else
        {
            tarefas.Add(novaTarefa);
            Console.WriteLine("Tarefa adicionada com sucesso!");
        }

        Console.WriteLine("\nPressione Enter para continuar...");
        Console.ReadKey();
    }

    static void ListarTarefas(List<string> tarefas)
    {
        Console.Clear();
        Console.WriteLine("=== LISTA DE TAREFAS ===");

        if (tarefas.Count == 0)
        {
            Console.WriteLine("Nenhuma tarefa cadastrada.");
        }
        else
        {
            for (int i = 0; i < tarefas.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {tarefas[i]}");
            }
        }

        Console.WriteLine("\nPressione Enter para voltar ao menu...");
        Console.ReadKey();
    }

    static void RemoverTarefa(List<string> tarefas)
    {
        Console.Clear();
        Console.WriteLine("=== REMOVER TAREFA ===");

        if (tarefas.Count == 0)
        {
            Console.WriteLine("Nenhuma tarefa para remover.");
            Console.WriteLine("\nPressione Enter para continuar...");
            Console.ReadKey();
            return;
        }

        for (int i = 0; i < tarefas.Count; i++)
        {
            Console.WriteLine($"{i + 1}. {tarefas[i]}");
        }

        Console.Write("\nDigite o número da tarefa a ser removida: ");
        string? entrada = Console.ReadLine();

        if (int.TryParse(entrada, out int numero) && numero >= 1 && numero <= tarefas.Count)
        {
            string tarefaRemovida = tarefas[numero - 1];
            tarefas.RemoveAt(numero - 1);
            Console.WriteLine($"\nTarefa \"{tarefaRemovida}\" removida com sucesso!");
        }
        else
        {
            Console.WriteLine("\nNúmero inválido.");
        }

        Console.WriteLine("\nPressione Enter para continuar...");
        Console.ReadKey();
    }
}
