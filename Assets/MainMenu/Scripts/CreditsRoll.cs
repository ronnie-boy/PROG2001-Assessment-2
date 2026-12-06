
using UnityEngine;

public class CreditsRoll : MonoBehaviour
{
    public float scrollSpeed = 60f;

    private RectTransform content;
    private RectTransform viewport;
    private bool isScrolling = false;

    void Awake()
    {
        InitialiseReferences();
    }

    void InitialiseReferences()
    {
        content = GetComponent<RectTransform>();
        viewport = transform.parent as RectTransform;
    }

    void Start()
    {
        ResetPosition();
    }

    void Update()
    {
        if (!isScrolling || content == null) return;

        content.anchoredPosition +=
            Vector2.up * scrollSpeed * Time.deltaTime;

        if (content.anchoredPosition.y >= content.rect.height)
        {
            isScrolling = false;
        }
    }

    void ResetPosition()
    {
        if (content == null || viewport == null)
        {
            Debug.LogError("CreditsRoll: Content or Viewport reference is missing!");
            return;
        }

        content.anchoredPosition = new Vector2(
            0,
            -viewport.rect.height
        );
    }

    public void RestartCredits()
    {
        InitialiseReferences();
        ResetPosition();
        isScrolling = true;
    }
}
