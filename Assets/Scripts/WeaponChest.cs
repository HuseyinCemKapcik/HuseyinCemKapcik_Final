using UnityEngine;

public class WeaponChest : Interactable
{
    [SerializeField] private string weaponName = "Iron Sword";

    protected override void Apply(Player player)
    {
        base.Apply(player);
        player.EquipWeapon(new Weapon(weaponName, amount));
    }

    public override string Describe()
    {
        return "Weapon Chest (" + weaponName + ", " + amount + " dmg)";
    }
}
