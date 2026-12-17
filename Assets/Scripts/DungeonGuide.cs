using System.Collections.Generic;
using UnityEngine;

public class DungeonGuide : MonoBehaviour
{
    private List<Interactable> items;
    private bool showList;

    private void Start()
    {
        items = new List<Interactable>(FindObjectsByType<Interactable>(FindObjectsSortMode.None));
        showList = false;

        foreach (Interactable item in items)
        {
            Debug.Log(item.Describe());
        }
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            showList = !showList;
        }
    }

    private void OnGUI()
    {
        GUI.skin.label.fontSize = 18;
        GUI.Label(new Rect(Screen.width - 330, 10, 320, 25), "Items: TAB");
        if (!showList)
        {
            return;
        }

        int line = 1;
        foreach (Interactable item in items)
        {
            if (item != null)
            {
                GUI.Label(new Rect(Screen.width - 330, 10 + line * 22, 320, 25), item.Describe());
                line++;
            }
        }
    }
}
