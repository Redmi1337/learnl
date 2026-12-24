using Classes;
namespace Checkfile
{
    public static class CheckFile
    {
        public static string? GetFilePath(string filename)
        {
            if (File.Exists(Path.Combine(Path.GetFullPath("premade_guides"), filename))) return Path.Combine(Path.GetFullPath("premade_guides"), filename);
            if (File.Exists(Path.Combine(Path.GetFullPath("user_guides"), filename))) return Path.Combine(Path.GetFullPath("user_guides"), filename);
            return null;
        }
    }

    public static class EditTable
    {
        public static string path;
        static public void Write(Guide guide)
        {
            File.WriteAllText(path, JsonSerializer.Serialize(guide));
            Console.WriteLine("Contents written successfully at" + DateTime.UtcNow);
        }
        static public void Read(ref Guide? guide)
        {
            if (JsonSerializer.Deserialize<Guide>(File.ReadAllText(path)) is null) {
                Console.WriteLine("Cannot read the contents. The file is empty");
                return;
            }
            guide = JsonSerializer.Deserialize<Guide>(File.ReadAllText(path));
            Console.WriteLine("Contents read successfully");
        }
    }
}
