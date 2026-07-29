using UnityEngine;
using TMPro;

public class InteractionPromptUI : MonoBehaviour
{
    [SerializeField] private GameObject promptRoot;
    [SerializeField] private TMP_Text promptText;

    private void Awake()
    {
        if (promptRoot != null) promptRoot.SetActive(false);
    }

    public void Show(string prompt)
    {
        if (promptText != null) promptText.text = $"Press E to {prompt}";
        if (promptRoot != null) promptRoot.SetActive(true);
    }

    public void Hide()
    {
        if (promptRoot != null) promptRoot.SetActive(false);
    }
}
