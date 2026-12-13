using UnityEngine;

public class BulletVisual : MonoBehaviour
{
    public SpriteRenderer spriteRenderer;

    public Sprite bulletUp;
    public Sprite bulletDown;
    public Sprite bulletRight;
    public Sprite bulletDiagonal;

    public void SetDirection(Vector2 direction)
    {
        spriteRenderer.flipX = false;
        spriteRenderer.flipY = false;

        spriteRenderer.transform.rotation =
            Quaternion.identity;

        bool horizontal = Mathf.Abs(direction.x) > 0.1f;
        bool vertical = Mathf.Abs(direction.y) > 0.1f;

        if (horizontal && vertical)
        {
            spriteRenderer.sprite = bulletDiagonal;

            spriteRenderer.flipX = direction.x < 0;
            spriteRenderer.flipY = direction.y < 0;
        }
        else if (horizontal)
        {
            spriteRenderer.sprite = bulletRight;

            spriteRenderer.flipX = direction.x < 0;
        }
        else
        {
            spriteRenderer.sprite = direction.y > 0
                ? bulletUp
                : bulletDown;
        }
    }
}