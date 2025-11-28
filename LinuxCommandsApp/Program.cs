using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using LinuxCommandsApp.Models;

namespace LinuxCommandsApp
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            string filePath = "commands.json";

            Console.WriteLine("=== LINUX COMMANDS REFERENCE ===\n");

            if (!File.Exists(filePath))
            {
                Console.WriteLine($"Error: Could not find '{filePath}' in the current directory.");
                Console.WriteLine("Make sure commands.json is in the same folder as Program.cs / .csproj.");
                return;
            }

            try
            {
                string json = File.ReadAllText(filePath);

                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };

                List<CommandInfo>? commands =
                    JsonSerializer.Deserialize<List<CommandInfo>>(json, options);

                if (commands == null || commands.Count == 0)
                {
                    Console.WriteLine("No commands were found in the JSON file.");
                    return;
                }

                Console.WriteLine($"Loaded {commands.Count} Linux commands from JSON.\n");
                Console.WriteLine("Name     | Category   | Description");
                Console.WriteLine(new string('-', 80));

                foreach (var command in commands)
                {
                    Console.WriteLine(command.ToDisplayString());
                    Console.WriteLine(new string('-', 80));
                }

                Console.WriteLine("\nEnd of list. Press any key to exit.");
                Console.ReadKey();
            }
            catch (JsonException ex)
            {
                Console.WriteLine("There was a problem parsing the JSON file:");
                Console.WriteLine(ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("An unexpected error occurred:");
                Console.WriteLine(ex.Message);
            }
        }
    }
}
