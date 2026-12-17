public class Weapon
{
    private string name;
    private int damage;

    public Weapon(string name, int damage)
    {
        this.name = name;
        this.damage = damage < 0 ? 0 : damage;
    }

    public string Name
    {
        get { return name; }
    }

    public int Damage
    {
        get { return damage; }
    }
}
