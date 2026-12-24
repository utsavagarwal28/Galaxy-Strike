using TMPro;
using UnityEngine;

public class DialogueLines : MonoBehaviour
{
    [SerializeField] string[] timelineTextLines;
    [SerializeField] TMP_Text dialogueText;

    int currentLineIndex = 0;

    public void NextDialogueLine()
    {
        currentLineIndex++;
        dialogueText.text = timelineTextLines[currentLineIndex];
    }
}
