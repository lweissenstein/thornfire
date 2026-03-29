using UnityEngine;
using System.Collections;

public class CastEffect : MonoBehaviour
{
    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
        gameObject.SetActive(false);
    }

    public void Play(float radius)
    {
        float size = radius * 2f;
        transform.localScale = new Vector3(size, size, 1f);
        gameObject.SetActive(true);
        StartCoroutine(HideWhenDone());
    }

    private IEnumerator HideWhenDone()
    {
        yield return null;
        AnimatorClipInfo[] clips = animator.GetCurrentAnimatorClipInfo(0);
        float clipLength = clips.Length > 0 ? clips[0].clip.length : 1f;
        yield return new WaitForSeconds(clipLength);
        gameObject.SetActive(false);
    }
}