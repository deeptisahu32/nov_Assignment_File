using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Log_OverLoaded
{
    internal class Program
    {
        static void Main(string[] args)
        {
            OverLoaded_Log overLoaded_Log = new OverLoaded_Log();
            overLoaded_Log.Log("System Started");
            overLoaded_Log.Log("overTime warning", 2);
            overLoaded_Log.Log("System Logout", DateTime.Now);
            overLoaded_Log.Log("System Closed", 2, DateTime.Now);
        }
    }
}
