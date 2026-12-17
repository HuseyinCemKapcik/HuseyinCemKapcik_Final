using UnityEngine;

public class CharacterSprite : MonoBehaviour
{
    [SerializeField] private Sprite[] southFrames;
    [SerializeField] private Sprite[] northFrames;
    [SerializeField] private Sprite[] eastFrames;
    [SerializeField] private Sprite[] westFrames;
    [SerializeField] private float frameTime = 0.4f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D body;
    private Sprite[] currentFrames;
    private int frameIndex;
    private float timer;

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        body = GetComponent<Rigidbody2D>();
        currentFrames = southFrames;
        frameIndex = 0;
        timer = 0f;
    }

    private void Update()
    {
        ChooseDirection();

        timer += Time.deltaTime;
        if (timer >= frameTime)
        {
            timer = 0f;
            frameIndex = (frameIndex + 1) % currentFrames.Length;
        }
        spriteRenderer.sprite = currentFrames[frameIndex % currentFrames.Length];
    }

    private void ChooseDirection()
    {
        if (body == null)
        {
            return;
        }
        Vector2 velocity = body.linearVelocity;
        if (velocity.sqrMagnitude < 0.01f)
        {
            return;
        }

        if (Mathf.Abs(velocity.x) > Mathf.Abs(velocity.y))
        {
            currentFrames = velocity.x > 0 ? eastFrames : westFrames;
        }
        else
        {
            currentFrames = velocity.y > 0 ? northFrames : southFrames;
        }
    }
}
