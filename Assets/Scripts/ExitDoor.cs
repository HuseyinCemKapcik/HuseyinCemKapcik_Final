using UnityEngine;

public class ExitDoor : Interactable
{
    private bool escaped;

    protected override void Apply(Player player)
    {
        escaped = true;
        Debug.Log("YOU ESCAPED with " + player.Health + " health!");
        Time.timeScale = 0f;
    }

    public override string Describe()
    {
        return "Exit Door";
    }

    private void OnGUI()
    {
        if (escaped)
        {
            GUI.skin.label.fontSize = 40;
            GUI.Label(new Rect(Screen.width / 2 - 200, Screen.height / 2 - 30, 500, 60), "YOU ESCAPED!");
        }
    }
}
