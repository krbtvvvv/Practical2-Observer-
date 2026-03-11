using System;
using System.Numerics;
using System.Text;

namespace PracticalWork2_Event
{
    class Program
    {
        static void Main(string[] args)
        {
            
            Console.OutputEncoding = Encoding.UTF8;
            Console.InputEncoding = Encoding.UTF8;

            
            Console.WriteLine("================================================");
            Console.WriteLine("ПРАКТИЧНА РОБОТА №2: ІВЕНТИ (EVENTS)");
            Console.WriteLine("================================================");
            Console.WriteLine();

            
            Console.WriteLine("TASK 1: КЛІМАТ-КОНТРОЛЬ РОЗУМНОГО БУДИНКУ");
            Console.WriteLine("------------------------------------------------");

            TemperatureSensor sensor = new TemperatureSensor();
            Display display = new Display();
            AirConditioner airConditioner = new AirConditioner();
            SecuritySystem security = new SecuritySystem();

            Console.WriteLine();
            Console.WriteLine("Підписуємо системи на подію TemperatureChanged...");

            sensor.TemperatureChanged += display.ShowTemperature;
            sensor.TemperatureChanged += airConditioner.ControlTemperature;
            sensor.TemperatureChanged += security.CheckTemperature;

            Console.WriteLine("Всі системи успішно підписано!");
            Console.WriteLine();

            Console.WriteLine("Змінюємо температуру:");
            Console.WriteLine("---------------------");

            sensor.SetTemperature(10);
            sensor.SetTemperature(22);
            sensor.SetTemperature(30);
            sensor.SetTemperature(42);
            sensor.SetTemperature(3);

            Console.WriteLine();
            Console.WriteLine("TASK 1 завершено.");
            Console.WriteLine("================================================");
            Console.WriteLine();

            
            Console.WriteLine("TASK 2: ІГРОВА СИСТЕМА (PLAYER DAMAGE)");
            Console.WriteLine("------------------------------------------------");

            Player player = new Player("Артем");
            UIHealthBar healthBar = new UIHealthBar();
            SoundSystem soundSystem = new SoundSystem();
            AchievementSystem achievementSystem = new AchievementSystem();
            GameLogger gameLogger = new GameLogger();

            Console.WriteLine();
            Console.WriteLine("Підписуємо системи на подію DamageTaken...");

            player.DamageTaken += healthBar.UpdateHealthBar;
            player.DamageTaken += soundSystem.PlayDamageSound;
            player.DamageTaken += achievementSystem.CheckAchievements;
            player.DamageTaken += gameLogger.LogDamage;

            Console.WriteLine("Всі системи успішно підписано!");
            Console.WriteLine();

            Console.WriteLine("Наносимо урон гравцю:");
            Console.WriteLine("---------------------");

            player.TakeDamage(20);
            player.TakeDamage(30);
            player.TakeDamage(35);
            player.TakeDamage(10);
            player.TakeDamage(10);

            Console.WriteLine();
            Console.WriteLine("TASK 2 завершено.");
            Console.WriteLine("================================================");

            Console.WriteLine();
            Console.WriteLine("Натисніть Enter для виходу...");
            Console.ReadLine();
        }
    }
}