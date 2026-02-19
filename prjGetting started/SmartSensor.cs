using System;
using System.Collections.Generic;
using System.Text;

namespace prjGetting_started
{
    public class SmartSensor
    {
        //properties
        public string Name;
        public double Temp;
        public bool isActive;

        public void PrintStatus()
        {
            Console.WriteLine("Sensor "+this.Name
                +" is reading "+Temp+"C");
        }
    }
}
