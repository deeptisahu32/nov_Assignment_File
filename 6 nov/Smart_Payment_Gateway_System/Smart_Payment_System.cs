using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Smart_Payment_Gateway_System
{
    interface ICommon_contract
    {
        void GetPaymentProcess();
        void DisplayPaymentDetails();

    }

    // Credit Card Payment


    class Credit_card : ICommon_contract
    {

    }
    
}
