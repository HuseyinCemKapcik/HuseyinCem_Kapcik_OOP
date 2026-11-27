public class Hero
{
    // Public fields
    public string name;
    public int hp;
    public int maxHp;
    public int power;
    public int wins;

    static Random random = new Random();


    public Hero(string name, int hp, int power)
    {
        this.name = name;
        this.hp = hp;
        this.maxHp = hp;
        this.power = power;
        this.wins = 0;
    }
    public void ShowInfo()
    {
        string status = IsAlive() ? "" : "  (down)";
        Console.WriteLine($"{name,-6} HP {hp,3}/{maxHp,-3}  Power {power,2}  Wins {wins}{status}");
    }

    public void TakeDamage(int amount)
    {
        hp -= amount;
        if (hp < 0) hp = 0;
    }

    // Restore hp to full
    public void Heal()
    {
        hp = maxHp;
    }

    public bool IsAlive()
    {
        return hp > 0;
    }

   
    public void Attack(Hero target)
    {
        int damage = power + random.Next(-5, 6); // power +- 5
        if (damage < 1) damage = 1;

        target.TakeDamage(damage);
        Console.WriteLine($"{name} hits {target.name}: -{damage} ({target.name} HP {target.hp})");
    }
}
