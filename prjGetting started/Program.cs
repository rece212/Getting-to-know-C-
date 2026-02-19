namespace prjGetting_started
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string sensorName = "Temp-01";
            int readingCount = 150;
            double currentTemp = 24.5;
            bool isActive = false;

            Console.WriteLine("Sensor: "+ sensorName);
            if(isActive==false)
            Console.WriteLine("Temp " + currentTemp + "C");
            Console.WriteLine("Test for lana");

            SmartSensor sensor = new SmartSensor();
            sensor.Name ="Hydro sensor temp";
            sensor.Temp = 40;
            sensor.isActive = true;

            sensor.PrintStatus();

            SmartSensor[] sensoraray = new SmartSensor[3];
            sensoraray[0] = sensor;
            sensoraray[1] = new SmartSensor { Temp = 12 ,
                isActive = false ,
                Name="Reeces sensor"};
            sensoraray[2] = new SmartSensor { Name = "Test" };
            Console.WriteLine("For loop");
            for (int i = 0; i < sensoraray.Length; i++)
            {
                Console.Write("({0})",i+1);
                sensoraray[i].PrintStatus();
            }
            Console.WriteLine("Foreach");
            foreach (var item in sensoraray)
            {
                Console.Write("({0})","Foreach : ");
                item.PrintStatus();
            }

            var Hello = "test";
            Hello = "7";


            Console.WriteLine("{0} C , Sensor name {1}",currentTemp,isActive);


        }
    }
}
