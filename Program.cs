using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            TextEditor editor = new TextEditor();
            MomentoManager manager = new MomentoManager(editor);

            Console.WriteLine("Memento pattern demo (Undo/Redo)");
            Console.WriteLine("---------------------------------------------");
            Console.WriteLine("append <text>    - Append some text to the editor:");
            Console.WriteLine("undo     - Undo the last change");
            Console.WriteLine("redo     - Redo the last undone change");
            Console.WriteLine("print    - print the current text");
            Console.WriteLine("exit     - Exit the application");
            Console.WriteLine("---------------------------------------------");

            while (true)
            {
                Console.Write("> ");
                string input = Console.ReadLine();
                if (input == null)
                {
                    continue;
                }
                string[] commandArgs = input.Split(new[] { ' ' }, 2, StringSplitOptions.RemoveEmptyEntries);
                if (commandArgs.Length == 0)
                {
                    continue;
                }
                string command = commandArgs[0].ToLower();

                switch (command)
                {
                    case "append":
                        if (commandArgs.Length < 2)
                        {
                            Console.WriteLine("Please provide text to append.");
                            continue;
                        }
                        manager.Save();
                        editor.Append(commandArgs[1]);
                        break;
                    case "undo":
                        if (!manager.Undo())
                        {
                            Console.WriteLine("Nothing to undo.");
                        }
                        break;
                    case "redo":
                        if (!manager.Redo())
                        {
                            Console.WriteLine("Nothing to redo.");
                        }
                        break;
                    case "print":
                        Console.WriteLine("Current text: " + editor.GetState());
                        break;
                    case "exit":
                        break;
                    default:
                        Console.WriteLine("Unknown command. Please try again.");
                        break;
                }

            }
        }
    }
}
