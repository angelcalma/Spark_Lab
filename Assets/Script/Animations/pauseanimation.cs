using UnityEngine;
using System.Collections;
using DG.Tweening;

public class pauseanimation : MonoBehaviour
{
    public Animator animator;
    public float pauseDuration = 2f;
    private Vector3 originalPosition;

    private void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();

        originalPosition = transform.position;
    }

    // This function can be triggered via Animation Event
    public void PauseAnimationMoment()
    {
        StartCoroutine(PauseAndResume());
    }

    private IEnumerator PauseAndResume()
    {
        // Pause
        animator.speed = 0f;


        // Wait for a few seconds
        yield return new WaitForSeconds(pauseDuration); // Use WaitForSecondsRealtime if Time.timeScale is 0

        animator.speed = 1f;

    }

    public void ResetToOriginalPosition()
    {
        transform.position = originalPosition;
    }



    public GameObject Indicators;

    public void ShowIndicators()
    {
        Indicators.SetActive(true);
        Indicators.transform.localScale = Vector3.zero;

        // Animate scale with 1-second delay
        Indicators.transform
            .DOScale(Vector3.one, 0.4f)
            .SetEase(Ease.OutBack)
            .SetDelay(.8f); // adjust the delay here
    }





}
