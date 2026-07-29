public interface IInteractable
{
    void Interact();

    // Optional: text shown in the on-screen prompt, e.g. "Examine" or "Open".
    string GetPrompt();
}
