using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;

namespace Pattern_assignment
{
    internal sealed class Logger
    {
        private Logger() { }
        private static Logger l = null;
        public static Logger Instance
        {
            get
            {
                if (l == null)
                {
                    l = new Logger();
                }
                return l;
            }
        } 
        public void WriteLog(string message)
        {
            string filepath = "app.log";
            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} | {message}";

            File.AppendAllText(filepath, line + Environment.NewLine);
            Console.WriteLine("Log written: " + line);


        }
        static void Main(string[] args)
        {

            var logger = Logger.Instance;     // get the single instance
            logger.WriteLog("Application started");
            logger.WriteLog("Database code triggered");

        }
    }
    
}
