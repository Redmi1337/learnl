using Classes;
namespace Checkfile
{
    public static class EditJson
    {
        private static string? _path;

        //NOTE: i dont think this is right and i might need to rewrite it
        static EditJson()
        {
            ChangeGuide();
        }

        //TODO: make better pathfinding
        public static string? path
        {
            get { return _path; }
            set { _path = ChangeGuide(value); }
        }

        //TODO: migrate to SQLite from freaking json, i hate it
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
        //TODO: change freaking json to sqlite there too, i hate working with json's
        private static void ChangeGuide()
        {
            var saved = JsonSerializer.Deserialize<Dictionary<string, string>>(File.ReadAllText("save.json"));
            if (saved is not null)
            {
                saved.TryGetValue("last_Guide", out string? saved_path);
                path = saved_path;
            }
        }

        //TODO: rewrite from json to sqlite when i finally migrate
        static public Guide? Read(int id)
        {
            if (String.IsNullOrWhiteSpace(path)) return null;
            var guideById = JsonSerializer.Deserialize<Dictionary<int, Guide>>(File.ReadAllText(path)) ?? [];
            if (guideById.TryGetValue(id, out Guide? tempGuide)) return tempGuide;
            return null;
        }
    }
}
