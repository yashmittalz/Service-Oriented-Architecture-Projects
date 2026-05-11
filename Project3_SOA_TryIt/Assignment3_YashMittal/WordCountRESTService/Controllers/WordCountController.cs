using System;
using System.Collections.Generic;
using Newtonsoft.Json; // Make sure you have this installed via NuGet
using System.Web.Http;

namespace WordCountRESTService.Controllers
{
    public class WordCountController : ApiController
    {
        /// <summary>
        /// Analyzes text and returns a JSON string containing word frequencies.
        /// </summary>
        /// <param name="text">The input text to be counted.</param>
        /// <returns>A JSON string of word counts.</returns>
        [HttpGet]
        [Route("api/wordcount/{text}")]
        public string GetWordCount(string text)
        {
            if (string.IsNullOrEmpty(text)) return "{}";

            string[] words = text.ToLower().Split(new char[] { ' ', '.', ',', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);
            Dictionary<string, int> counts = new Dictionary<string, int>();

            foreach (string word in words)
            {
                if (counts.ContainsKey(word)) counts[word]++;
                else counts[word] = 1;
            }

            // Using Newtonsoft.Json or System.Text.Json to serialize
            return JsonConvert.SerializeObject(counts);
        }
    }
}