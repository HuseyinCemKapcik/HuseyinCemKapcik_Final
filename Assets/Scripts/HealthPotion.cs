public class HealthPotion : Interactable
{
    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.Heal(amount);
    }

    public override string Describe()
    {
        return "Health Potion (+" + amount + " HP)";
    }
}
