using UnityEngine;

public class SpriteAnimator : MonoBehaviour
{
    [SerializeField] private Sprite[] frames;
    [SerializeField] private float framesPerSecond = 8f;

    private SpriteRenderer spriteRenderer;
    private float timer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        timer = Random.Range(0f, 1f);
    }

    private void Update()
    {
        if (frames == null || frames.Length == 0)
        {
            return;
        }
        timer += Time.deltaTime;
        int index = (int)(timer * framesPerSecond) % frames.Length;
        spriteRenderer.sprite = frames[index];
    }
}
