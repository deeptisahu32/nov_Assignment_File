using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Test_Assignment
{
    internal class Testing_Async
    {
        public async Task<int> GetMarksAsync()
        {
            await Task.Delay(1000);
            return 90;
        }
    }
}
