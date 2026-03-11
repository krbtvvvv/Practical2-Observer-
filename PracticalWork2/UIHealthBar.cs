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
            Console.Write(i < filledLength ? "#" : "-");
        }
        Console.WriteLine("] " + currentHealth + "%");
    }
}