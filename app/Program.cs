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

            //EditTable.Write(guide);

            var fuu = new Guide();
            bool running = true;
            while (running)
            {
                user_input = Console.ReadLine();
                if (user_input == "help") Console.WriteLine(@"Type change_guide to change guide, then type guide number
Type exit to exit the program");

                if (user_input == "change_guide")
                {
                    fuu = EditJson.Read(Convert.ToInt32(Console.ReadLine()));
                    Console.WriteLine(fuu);
                }

                if (user_input == "exit") running = false; //TODO: i need to make a proper loop and not this fuckery
            }
        }
    }
}
