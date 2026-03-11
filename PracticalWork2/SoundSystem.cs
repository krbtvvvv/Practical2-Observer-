using System;

namespace PracticalWork2_Event
{
    public class SoundSystem
    {
        public void PlayDamageSound(int currentHealth, int damage)
        {
            Console.WriteLine("   SoundSystem: Відтворюється звук отримання урону (-" + damage + " HP)");

            if (currentHealth <= 20 && currentHealth > 0)
            {
                Console.WriteLine("   SoundSystem: Відтворюється звук КРИТИЧНОГО СТАНУ! (HP ≤ 20)");
            }
        }
    }
}