using UnityEngine;
using System.Collections;

public class S_SlashEffect : MonoBehaviour
{
    public Sprite[] slashSprites;
    public float frameDelay = 0.1f;
    public Vector3 offset;

    private SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.enabled = false;
    }

    public void PlaySlash(Vector3 position)
    {
        StopAllCoroutines();
        StartCoroutine(PlaySlashCoroutine(position));
    }

    private IEnumerator PlaySlashCoroutine(Vector3 position)
    {
        transform.position = position + offset;
        sr.enabled = true;

        foreach (var sprite in slashSprites)
        {
            sr.sprite = sprite;
            yield return new WaitForSeconds(frameDelay);
        }

        sr.enabled = false;
    }
}
