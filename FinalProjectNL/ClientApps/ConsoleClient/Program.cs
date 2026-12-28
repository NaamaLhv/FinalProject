using Model;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
//TrackCareDB
namespace ConsoleClient
{
    internal class Program
    {
        static void Main(string[] args)
        {
        
        }
        // פונקציות עזר להדפסת עברית תקינה בחלון
        private static void WriteHebrew(string text)
        {
            string[] lines = text.Split('\n');
            foreach (string line in lines)
            {
                string reversed = Regex.Replace(line, @"[\u0590-\u05FF][\u0590-\u05FF\s""'\-]*[\u0590-\u05FF]|[\u0590-\u05FF]",
                    m => new string(m.Value.Reverse().ToArray()));
                Console.WriteLine(reversed);
            }
        }
    }

}
