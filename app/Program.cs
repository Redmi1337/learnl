global using System.IO;
global using System.Text.Json;
using Checkfile;
using Classes;
namespace leanl
{
    class Program
    {
        static void Main()
        {
            string? user_input;

            var fuu = new Guide();
            bool running = true;
            while (running) //TODO: i need to make a proper loop and not this fuckery
            {
                user_input = Console.ReadLine();
                switch(user_input)
                {
                    case "help":
                        Console.WriteLine(
                        @"Type change_guide to change guide, then type guide number",
                        @"Type exit to exit the program");
                        break;
                    case "change_guide":
                        fuu = EditJson.Read(Convert.ToInt32(Console.ReadLine()));
                        Console.WriteLine(fuu);
                        break;
                    case "exit":
                        running = false;
                        break;
                }
            }
        }
    }
}
