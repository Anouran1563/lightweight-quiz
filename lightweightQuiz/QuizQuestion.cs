using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace lightweight_Quiz
{
    public class QuizQuestion
    {
        [JsonPropertyName("id")]
        public string Id { get; set; } = string.Empty;

        [JsonPropertyName("question")]
        public string Question { get; set; } = string.Empty;

        [JsonPropertyName("options")]
        public List<QuizOption> Options { get; set; } = new();

        [JsonPropertyName("correctOptionId")]
        public List<string> CorrectOptionIds { get; set; } = new();
    }
}
