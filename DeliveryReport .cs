using System;
using System.Collections.Generic;
using System.Text;

namespace assignment_08
{
    internal class DeliveryReport
    {
        public void PrintInsurance(IInsurable c)
        {
            c.CalculateInsurance();
        }

        public void PrintShipment(ITrackable s)
        {

            Console.WriteLine(s.GetTrackingStatus());
        }
    }
}
