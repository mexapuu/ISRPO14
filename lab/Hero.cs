public class Hero
{
    public string Name { get; private set; }
    public int Health { get; private set; }
    public int MaxHealth { get; private set; }
    public int Experience { get; private set; }
    public int Level { get; private set; }

    public Hero(string name, int maxHealth)
    {
        Name = string.IsNullOrWhiteSpace(name) ? "Безымянный" : name.Trim();
        MaxHealth = maxHealth < 1 ? 1 : maxHealth;
        Health = MaxHealth;
        Experience = 0;
        Level = 1;
    }

    public bool IsAlive()
    {
        return Health > 0;
    }

    public void TakeDamage(int damage)
    {
        if (damage <= 0) return;
        Health -= damage;
        if (Health < 0) Health = 0;
    }

    public void Heal(int amount)
    {
        if (amount <= 0) return;
        Health += amount;
        if (Health > MaxHealth) Health = MaxHealth;
    }

    public bool CanGainExperience(int amount)
    {
        if (amount <= 0)
        {
            return false;
        }
        return amount <= int.MaxValue - Experience;
    }

    public void GainExperience(int amount)
    {
        if (!CanGainExperience(amount))
        {
            return;
        }
        Experience += amount;
    }

    public string GetInfo()
    {
        return $">>> {Name} <<<\nЗдоровье: {Health}\nУровень: {Level}\nОпыт: {Experience}";
    }
}