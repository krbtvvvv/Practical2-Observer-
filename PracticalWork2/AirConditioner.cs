using System;

namespace PracticalWork2_Event
{
    public class AirConditioner
    {
        public void ControlTemperature(double temperature)
        {
            if (temperature < 17)
            {
                Console.WriteLine("   КОНДИЦІОНЕР: Увімкнено ОБІГРІВ (температура " + temperature + "°C < 17°C)");
            }
            else if (temperature <= 25)
            {
                Console.WriteLine("   КОНДИЦІОНЕР: Вимкнений (температура " + temperature + "°C в нормі 17-25°C)");
            }
            else
            {
                Console.WriteLine("   КОНДИЦІОНЕР: Увімкнено ОХОЛОДЖЕННЯ (температура " + temperature + "°C > 25°C)");
            }
        }
    }
}