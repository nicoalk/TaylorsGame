using UnityEngine;

public class StoryObject : MonoBehaviour, IInteractable
{
    [SerializeField] private string prompt = "Examine";
    [TextArea]
    [SerializeField] private string message = "It's a placeholder note. Real content comes later.";

    public string GetPrompt() => prompt;

    public void Interact()
    {
        Debug.Log(message);
    }
}
