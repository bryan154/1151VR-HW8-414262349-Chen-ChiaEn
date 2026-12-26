using UnityEngine;

public class ClimbCamera : MonoBehaviour
{
    public Transform player;
    public Transform backdrop;
    public bool clearScreen;

    void LateUpdate()
    {
        if (player) transform.position = new Vector3(0, player.position.y + 2.1f, -10);
        Camera cam = GetComponent<Camera>();
        if (clearScreen)
        {
            // Fit the entire portrait illustration on every display.
            cam.orthographicSize = Mathf.Max(5.12f, 2.885f / cam.aspect);
        }
        else
        {
            cam.orthographicSize = Mathf.Max(4.5f, 2.9f / cam.aspect);
            backdrop.localScale = new Vector3(cam.orthographicSize * 2 * cam.aspect / 2.93f,
                cam.orthographicSize * 2 / 2.93f, 1);
        }
    }

    void Update()
    {
        if (clearScreen && Input.GetMouseButtonDown(0))
            UnityEngine.SceneManagement.SceneManager.LoadScene("GameScene");
    }

    void OnGUI()
    {
        if (clearScreen || !player) return;
        float scale = Mathf.Clamp(Mathf.Min(Screen.width / 460f, Screen.height / 720f), 0.7f, 2f);
        GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1));
        var title = new GUIStyle(GUI.skin.label) { fontSize = 20, fontStyle = FontStyle.Bold };
        var small = new GUIStyle(GUI.skin.label) { fontSize = 13 };
        GUI.Label(new Rect(18, 12, 250, 32), "Moonpost", title);
        int step = Mathf.Clamp(Mathf.FloorToInt((player.position.y - 0.4f) / 1.15f), 0, 5);
        GUI.Label(new Rect(20, 43, 280, 25), "CLOUD MAIL   /   " + Mathf.RoundToInt(step * 20) + "% HEIGHT", small);
        if (player.position.y < 1.8f)
            GUI.Label(new Rect(20, Screen.height / scale - 42, 360, 30), "Move  ←  →       Jump  SPACE       Reach the flag", small);
    }
}
