using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshPro))]
public class Score : MonoBehaviour
{
    [SerializeField] private const float distanceFromCamera = 1.0f;
    [SerializeField] private const float scale = 0.1f; // too lazy to configure it in unity cause it's already so tiny

    private static TextMeshPro text;
    private static int score = 0;


    private Camera cam;

    void Start()
    {
        cam = GetComponentInParent<Camera>();
        text = GetComponent<TextMeshPro>();
        text.text = "Score: 0";
    }

    void LateUpdate()
    {
        float safeDistance = Mathf.Max(distanceFromCamera, cam.nearClipPlane + 0.05f);
        Vector3 viewportPos = new(0.95f, 0.95f, safeDistance);
        transform.position = cam.ViewportToWorldPoint(viewportPos);
        transform.localScale = Vector3.one * scale;
    }

    public static void addScore()
    {
        text.text = "Score: " + ++score;
    }

    public static int getScore()
    {
        return score;
    }
}
