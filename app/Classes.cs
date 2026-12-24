using System.Text.Json.Serialization;

namespace Classes
{
    public class Guide
    {
        [JsonPropertyName("id")]
        int id;
        [JsonPropertyName("title")]
        string title;
        [JsonPropertyName("description")]
        string description;
        [JsonPropertyName("task")]
        string task;
        public Guide() { }
        public Guide(int id, string title, string description, string task)
        {
            this.id = id;
            this.title = title;
            this.description = description;
            this.task = task;
        }
        public override string ToString()
        {
            return $"ID:\t{id}\nTitle:\t{title}\nDescription:\t{description}\nTask:\t{task}\n";
        }
        //TODO: create tasks for user to complete and check for their completion
        //This will do for now but i need to change this urgently cause this sucks and serve no purpose
    }
}
