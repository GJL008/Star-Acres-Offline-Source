using UnityEngine;

public sealed class LegacyGUITexture : MonoBehaviour
{
    public Texture texture;
    public Color color = Color.white;

    private void OnGUI()
    {
        if (Event.current.type != EventType.Repaint || !texture) return;
        var previous = GUI.color;
        GUI.color = color;
        GUI.DrawTexture(new Rect(0, 0, Screen.width, Screen.height), texture);
        GUI.color = previous;
    }
}
