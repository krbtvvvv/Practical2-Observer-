using System;

namespace PracticalWork2_Event
{
    public class SecuritySystem
    {
        public void CheckTemperature(double temperature)
        {
            if (temperature > 40)
            {
                Console.WriteLine("   СИСТЕМА БЕЗПЕКИ: ТРИВОГА! ПЕРЕГРІВ! (температура " + temperature + "°C > 40°C)");
            }

            if (temperature < 5)
            {
                Console.WriteLine("   СИСТЕМА БЕЗПЕКИ: ПОПЕРЕДЖЕННЯ! РИЗИК ЗАМЕРЗАННЯ! (температура " + temperature + "°C < 5°C)");
            }
        }
    }
}