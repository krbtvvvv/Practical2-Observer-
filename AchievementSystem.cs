using System;

namespace PracticalWork2_Event
{
    public class AchievementSystem
    {
        private bool halfHealthEarned = false;
        private bool deathEarned = false;

        public void CheckAchievements(int currentHealth, int damage)
        {
            if (currentHealth <= 50 && currentHealth > 0 && !halfHealthEarned)
            {
                Console.WriteLine("   AchievementSystem: ОТРИМАНО АЧІВКУ 'Половина здоров'я' (HP = " + currentHealth + ")");
                halfHealthEarned = true;
            }

            if (currentHealth <= 0 && !deathEarned)
            {
                Console.WriteLine("   AchievementSystem: ОТРИМАНО АЧІВКУ 'Перша смерть'");
                deathEarned = true;
            }
        }
    }
}