using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Log_OverLoaded
{
    public class OverLoaded_Log
    {
        public void Log(string message)
        {
            Console.WriteLine($"Message : {message}");
        }
        public void Log(string message,int level)
        {
            Console.WriteLine($"Messsage : {message} , Level {level}");
        }
        public void Log(string message,DateTime time)
        {
            Console.WriteLine($"Message : {message} , Time {time}");
        }
        public void Log(string message,int level,DateTime time)
        {
            Console.WriteLine($"Message : {message} , Level {level} , Time {time}");
        }
    }
}
