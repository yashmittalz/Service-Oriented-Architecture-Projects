using System;
using System.Xml.Schema;
using System.Xml;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.IO;

namespace ConsoleApp1
{
    public class Submission
    {
        // UPDATE THESE WITH YOUR GITHUB PAGES LINKS
        public static string xmlURL = "https://yashmittalz.github.io/cse445_a4/NationalParks.xml";
        public static string xmlErrorURL = "https://yashmittalz.github.io/cse445_a4/NationalParksErrors.xml";
        public static string xsdURL = "https://yashmittalz.github.io/cse445_a4/NationalParks.xsd";

        public static void Main(string[] args)
        {
            Console.WriteLine("--- Testing Valid XML ---");
            Console.WriteLine(Verification(xmlURL, xsdURL));

            Console.WriteLine("\n--- Testing Invalid XML ---");
            Console.WriteLine(Verification(xmlErrorURL, xsdURL));

            Console.WriteLine("\n--- Converting to JSON ---");
            Console.WriteLine(Xml2Json(xmlURL));

            Console.ReadLine(); // Keep window open
        }

        public static string Verification(string xmlUrl, string xsdUrl)
        {
            string result = "No errors are found";
            List<string> errors = new List<string>();

            try
            {
                XmlReaderSettings settings = new XmlReaderSettings();
                settings.Schemas.Add(null, xsdUrl);
                settings.ValidationType = ValidationType.Schema;
                settings.ValidationFlags |= XmlSchemaValidationFlags.ProcessIdentityConstraints | XmlSchemaValidationFlags.ReportValidationWarnings;
                settings.ValidationEventHandler += (sender, e) => {
                    errors.Add(e.Message);
                };

                using (XmlReader reader = XmlReader.Create(xmlUrl, settings))
                {
                    while (reader.Read()) { }
                }
            }
            catch (Exception ex) { return ex.Message; }

            if (errors.Count > 0) return string.Join("\n", errors);
            return result;
        }

        public static string Xml2Json(string xmlUrl)
        {
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.Load(xmlUrl);
                // This utilizes the Newtonsoft library to handle the conversion
                return JsonConvert.SerializeXmlNode(doc, Newtonsoft.Json.Formatting.Indented);
            }
            catch (Exception ex) { return "Error: " + ex.Message; }
        }
    }
}