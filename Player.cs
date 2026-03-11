using System;

namespace PracticalWork2_Event
{
    public class Player
    {
        private int _health;
        public event Action<int, int> DamageTaken;
        public string Name { get; set; }

        public int Health
        {
            get { return _health; }
            private set
            {
                int oldHealth = _health;
                _health = Math.Max(0, value);

                if (oldHealth > _health)
                {
                    int damage = oldHealth - _health;
                    Console.WriteLine();
                    Console.WriteLine("ГРАВЕЦЬ " + Name + ": отримав " + damage + " урону. Здоров'я: " + _health + "/100");
                    DamageTaken?.Invoke(_health, damage);
                }
            }
        }

        public Player(string name)
        {
            Name = name;
            _health = 100;
        }

        public void TakeDamage(int damage)
        {
            if (damage > 0)
                Health -= damage;
        }
    }
}