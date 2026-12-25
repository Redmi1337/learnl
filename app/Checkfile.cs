using Classes;
namespace Checkfile
{
    public static class EditJson
    {
        private static string? _path = null;
        /*static EditJson()
        {
            using JsonDocument saved = JsonDocument.Parse(_path);
            saved.RootElement.TryGetProperty("saved", out JsonElement guide_name);
            path = guide_name.GetString();
            Console.WriteLine(path);
        }*/
        public static string? path
        {
            get { return _path; }
            set { _path = ChangeGuide(value); }
        }
        private static string? ChangeGuide(string? filename)
        {
            if (String.IsNullOrWhiteSpace(filename)) return null;
            string[] directories = ["premade_guides", "user_guides"];
            foreach(string dir in directories)
            {
                string candidate = Path.Combine(AppContext.BaseDirectory, dir, filename);
                if (File.Exists(candidate)) return candidate;
            }

            return null;
        }
        static public Guide? Read(int id)
        {
            var guideById = JsonSerializer.Deserialize<Dictionary<int, Guide>>(File.ReadAllText(path)) ?? [];
            if (guideById.TryGetValue(id, out Guide? tempGuide)) return tempGuide;
            return null;
        }
        /*static public void Write(Guide guide) //TODO: to make a proper realisation
        {

        }*/
    }
}
