public class SpikeTrap : Interactable
{
    protected override void Apply(Player player)
    {
        player.TakeDamage(amount);
    }

    public override string Describe()
    {
        return "Spike Trap (-" + amount + " HP)";
    }
}
