using System;

namespace PracticalWork2_Event
{
    public class UIHealthBar
    {
        public void UpdateHealthBar(int currentHealth, int damage)
        {
            Console.WriteLine("   UIHealthBar: Поточне здоров'я = " + currentHealth);

            int barLength = 20;
            int filledLength = (int)((double)currentHealth / 100 * barLength);

            Console.Write("   Шкала HP: [");
            for (int i = 0; i < barLength; i++)
            {
                if (i < filledLength)
                    Console.Write("█");
                else
                    Console.Write("░");
            }
            Console.WriteLine("] " + currentHealth + "%");
        }
    }
}