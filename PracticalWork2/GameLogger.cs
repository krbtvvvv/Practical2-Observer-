using System;

namespace PracticalWork2_Event
{
    public class GameLogger
    {
        public void LogDamage(int currentHealth, int damage)
        {
            Console.WriteLine("   GameLogger: [ЛОГ] Отримано " + damage + " урону. Поточне HP: " + currentHealth);
        }
    }
}