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
            //string? user_input;
            var guide = new Guide(0, "Introduction", "Intro to python", "I dont know yet");

            //EditTable.Write(guide);

            Console.ReadKey();
            //EditJson.path = "python_guide.json";
            var fuu = new Guide();
            fuu = EditJson.Read(0);
            Console.WriteLine(fuu);
            fuu = EditJson.Read(1);
            Console.WriteLine(fuu);


            /*while (true)
            {
                user_input = Console.ReadLine();

                if (user_input == "exit") break; //TODO: i need to make a proper loop and not this fuckery
            }*/
        }
    }
}
