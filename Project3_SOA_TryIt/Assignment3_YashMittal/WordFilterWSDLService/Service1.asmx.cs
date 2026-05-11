using System;
using System.Web.Services;
using System.Text.RegularExpressions;

namespace WordFilterWSDLService
{
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    public class Service1 : System.Web.Services.WebService
    {
        /// <summary>
        /// Analyzes a string of words and filters out function words (stop words) 
        /// such as a, an, in, on, the, is, are, am. It also removes XML/HTML tags.
        /// This is used in the Travel Booking App to clean up user travel reviews.
        /// </summary>
        /// <param name="str">The input string (e.g., a travel review) to be filtered.</param>
        /// <returns>A clean string with the stop words and XML tags removed.</returns>
        [WebMethod]
        public string WordFilter(string str)
        {
            // 1. If the string is empty, return an empty string
            if (string.IsNullOrEmpty(str))
            {
                return "";
            }

            // 2. Remove XML/HTML tags using a Regular Expression
            string noTags = Regex.Replace(str, "<.*?>", " ");

            // 3. Define the stop words requested by the assignment
            string[] stopWords = { "a", "an", "in", "on", "the", "is", "are", "am" };

            // 4. Split the input string into individual words based on spaces and punctuation
            string[] words = noTags.Split(new char[] { ' ', '\t', '\n', '\r', ',', '.', ';', '!' }, StringSplitOptions.RemoveEmptyEntries);

            string result = "";

            // 5. Loop through each word and keep it only if it is NOT a stop word
            foreach (string word in words)
            {
                bool isStopWord = false;
                foreach (string stopWord in stopWords)
                {
                    // Check if the word matches a stop word (ignoring upper/lowercase)
                    if (word.Equals(stopWord, StringComparison.OrdinalIgnoreCase))
                    {
                        isStopWord = true;
                        break;
                    }
                }

                // If it is not a stop word, add it to our final result
                if (!isStopWord)
                {
                    result += word + " ";
                }
            }

            // 6. Return the final string, trimming the extra space at the very end
            return result.Trim();
        }
    }
}