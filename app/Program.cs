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

            string? path = CheckFile.GetFilePath("python_guide.json");
            if (!String.IsNullOrEmpty(path)) EditTable.path = path;
            var guide = new Guide(0, "Introduction", "Intro to python", "I dont know yet");
            //EditTable.Write(guide);
            Console.ReadKey();
            var fuu = new Guide();
            EditTable.Read(ref fuu);
            Console.WriteLine(fuu);

            /*while (true)
            {
                user_input = Console.ReadLine();

                if (user_input == "exit") break; //TODO: i need to make a proper loop and not this fuckery
            }*/
        }
    }
}
