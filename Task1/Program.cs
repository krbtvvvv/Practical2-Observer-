using System;
using System.Text;

namespace PracticalWork2
{
    class TemperatureSensor
    {
        public event Action<double> TemperatureChanged;

        public void SetTemperature(double temperature)
        {
            Console.WriteLine("Температура змінилась: " + temperature + " C");
            TemperatureChanged?.Invoke(temperature);
        }
    }

    class Display
    {
        public void ShowTemperature(double temp)
        {
            Console.WriteLine("Дисплей: " + temp + " C");
        }
    }

    class AirConditioner
    {
        public void Control(double temp)
        {
            if (temp < 17)
                Console.WriteLine("Кондиціонер: Увімкнено обігрів");
            else if (temp <= 25)
                Console.WriteLine("Кондиціонер: Вимкнений");
            else
                Console.WriteLine("Кондиціонер: Увімкнено охолодження");
        }
    }

    class SecuritySystem
    {
        public void Check(double temp)
        {
            if (temp > 40)
                Console.WriteLine("Система безпеки: Перегрів");

            if (temp < 5)
                Console.WriteLine("Система безпеки: Ризик замерзання");
        }
    }

    class Player
    {
        public int HP = 100;

        public event Action<int, int> DamageTaken;

        public void TakeDamage(int damage)
        {
            HP -= damage;
            Console.WriteLine("Гравець отримав урон: " + damage);
            DamageTaken?.Invoke(HP, damage);
        }
    }

    class UIHealthBar
    {
        public void ShowHP(int hp, int damage)
        {
            Console.WriteLine("Поточне здоров'я: " + hp);
        }
    }

    class SoundSystem
    {
        public void PlaySound(int hp, int damage)
        {
            Console.WriteLine("Звук отримання урону");

            if (hp <= 20)
                Console.WriteLine("Критичний стан здоров'я");
        }
    }

    class AchievementSystem
    {
        public void Check(int hp, int damage)
        {
            if (hp <= 50 && hp > 0)
                Console.WriteLine("Досягнення: Половина здоров'я");

            if (hp <= 0)
                Console.WriteLine("Досягнення: Перша смерть");
        }
    }

    class GameLogger
    {
        public void Log(int hp, int damage)
        {
            Console.WriteLine("Лог: отримано " + damage + " урону, HP = " + hp);
        }
    }

    class Program
    {
        static void Main()
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("Завдання 1: Клімат-контроль");

            TemperatureSensor sensor = new TemperatureSensor();
            Display display = new Display();
            AirConditioner ac = new AirConditioner();
            SecuritySystem security = new SecuritySystem();

            sensor.TemperatureChanged += display.ShowTemperature;
            sensor.TemperatureChanged += ac.Control;
            sensor.TemperatureChanged += security.Check;

            sensor.SetTemperature(10);
            sensor.SetTemperature(22);
            sensor.SetTemperature(30);
            sensor.SetTemperature(42);

            Console.WriteLine();

            Console.WriteLine("Завдання 2: Система отримання урону");

            Player player = new Player();
            UIHealthBar ui = new UIHealthBar();
            SoundSystem sound = new SoundSystem();
            AchievementSystem achievements = new AchievementSystem();
            GameLogger logger = new GameLogger();

            player.DamageTaken += ui.ShowHP;
            player.DamageTaken += sound.PlaySound;
            player.DamageTaken += achievements.Check;
            player.DamageTaken += logger.Log;

            player.TakeDamage(20);
            player.TakeDamage(30);
            player.TakeDamage(40);
            player.TakeDamage(20);
        }
    }
}