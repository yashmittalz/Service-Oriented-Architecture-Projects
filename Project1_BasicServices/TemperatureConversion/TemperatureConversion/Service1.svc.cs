using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;

namespace Assignment1Services
{
    // NOTE: You can use the "Rename" command on the "Refactor" menu to change the class name "Service1" in code, svc and config file together.
    // NOTE: In order to launch WCF Test Client for testing this service, please select Service1.svc or Service1.svc.cs at the Solution Explorer and start debugging.
    public class Service1 : IService1
    {
        public string GetData(int value)
        {
            return string.Format("You entered: {0}", value);
        }

        public CompositeType GetDataUsingDataContract(CompositeType composite)
        {
            if (composite == null)
            {
                throw new ArgumentNullException("composite");
            }
            if (composite.BoolValue)
            {
                composite.StringValue += "Suffix";
            }
            return composite;
        }

        // Formula: (0°C × 9/5) + 32 = 32°F
        public int c2f(int c)
        {
            // We multiply by 9 first before dividing by 5. 
            // Since these are integers, dividing 9/5 first would result in 1 due to integer truncation.
            return (c * 9 / 5) + 32;
        }

        // Formula: (32°F − 32) × 5/9 = 0°C
        public int f2c(int f)
        {
            return (f - 32) * 5 / 9;
        }

        // --- NEW TASK 2 CODE BELOW ---

        public string sort(string s)
        {
            // 1. Validation: If the string is empty or null, return it immediately to avoid errors.
            if (string.IsNullOrEmpty(s)) return "";

            // 2. Splitting: Split the input string by commas.
            string[] items = s.Split(',');

            // 3. Conversion: Create a list to hold the parsed numbers.
            List<double> numbers = new List<double>();

            foreach (string item in items)
            {
                // TryParse is safer than Parse. It prevents the app from crashing if a user enters "1,a,2"
                if (double.TryParse(item, out double num))
                {
                    numbers.Add(num);
                }
            }

            // 4. Sorting: Use the built-in library function to sort the list (ascending order).
            numbers.Sort();

            // 5. Joining: Convert the sorted numbers back to a comma-separated string.
            // string.Join automatically puts the comma between elements.
            return string.Join(",", numbers);
        }
    }
}
