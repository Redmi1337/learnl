using Classes;
namespace Checkfile
{
    public static class EditJson
    {
        private static string? _path;

        static EditJson()
        {
            ChangeGuide();
        }

        public static string? path
        {
            get { return _path; }
            set { _path = ChangeGuide(value); }
        }

        private static string? ChangeGuide(string? filename)
        {
            if (String.IsNullOrWhiteSpace(filename)) return null;
            string[] directories = ["premade_guides", "user_guides"];
            foreach (string dir in directories)
            {
                string candidate = Path.Combine(AppContext.BaseDirectory, dir, filename);
                if (File.Exists(candidate)) return candidate;
            }
            return null;
        }

        private static void ChangeGuide()
        {
            var saved = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText("save.json"));
            if (saved is not null)
            {
                saved.TryGetValue("last_Guide", out string? saved_path);
                path = saved_path;
            }
        }

        static public Guide? Read(int id)
        {
            if (String.IsNullOrWhiteSpace(path)) return null;
            var guideById = JsonSerializer.Deserialize<Dictionary<int, Guide>>(File.ReadAllText(path)) ?? [];
            if (guideById.TryGetValue(id, out Guide? tempGuide)) return tempGuide;
            return null;
        }

        /*static public void Write(Guide guide) //TODO: to make a proper realisation
        {

        }*/
    }
}
