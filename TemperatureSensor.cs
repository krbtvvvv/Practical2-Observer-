using System;

namespace PracticalWork2_Event
{
    public class TemperatureSensor
    {
        private double _currentTemperature;
        public event Action<double> TemperatureChanged;

        public void SetTemperature(double temperature)
        {
            if (_currentTemperature != temperature)
            {
                _currentTemperature = temperature;
                Console.WriteLine();
                Console.WriteLine("ДАТЧИК: Температура змінилась на " + temperature + "°C");
                TemperatureChanged?.Invoke(temperature);
            }
        }
    }
}