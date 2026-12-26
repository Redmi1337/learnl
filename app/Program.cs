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
            //NOTE: i think this is proper enough for now
            //TODO: yeah, i better rework this when i start using avalonia or some shit
            while (running)
            {
                user_input = Console.ReadLine();
                switch(user_input)
                {
                    case "help":
                        Console.WriteLine(
                        """
                        Type change_guide to change guide, then type guide number
                        Type exit to exit the program
                        """);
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
