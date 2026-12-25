using System.Text.Json.Serialization;

namespace Classes
{
    public class Guide
    {
        [JsonInclude, JsonPropertyName("id")]
        private int? id;
        [JsonInclude, JsonPropertyName("title")]
        private string? title;
        [JsonInclude, JsonPropertyName("description")]
        private string? description;
        [JsonInclude, JsonPropertyName("task")]
        private string? task;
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
        //This will do for now but i need to change this urgently cause this sucks and serves no purpose
    }
}
