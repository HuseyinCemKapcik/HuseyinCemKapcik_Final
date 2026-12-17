using UnityEngine;

public class Interactable : MonoBehaviour
{
    [SerializeField] protected int amount = 10;
    [SerializeField] protected bool destroyOnUse = true;
    [SerializeField] protected float useInterval = 0f;

    private float nextUseTime;

    private void OnTriggerStay2D(Collider2D other)
    {
        if (Time.time < nextUseTime)
        {
            return;
        }

        Player player = other.GetComponent<Player>();
        if (player == null || !player.IsAlive)
        {
            return;
        }

        Apply(player);
        nextUseTime = Time.time + useInterval;

        if (destroyOnUse)
        {
            Destroy(gameObject);
        }
    }

    protected virtual void Apply(Player player)
    {
        Debug.Log(player.name + " used " + name);
    }

    public virtual string Describe()
    {
        return name;
    }
}
