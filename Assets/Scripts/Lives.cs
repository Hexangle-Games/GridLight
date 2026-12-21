using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshPro))]
public class Lives : MonoBehaviour
{
    [SerializeField] private const float distanceFromCamera = 1.0f;
    [SerializeField] private const float scale = 0.1f; // too lazy to configure it in unity cause it's already so tiny

    private static TextMeshPro text;
    private static int lives = 3;


    private Camera cam;

    void Start()
    {
        cam = GetComponentInParent<Camera>();
        text = GetComponent<TextMeshPro>();
        text.text = "Lives: 3";
    }

    void LateUpdate()
    {
        float safeDistance = Mathf.Max(distanceFromCamera, cam.nearClipPlane + 0.05f);
        Vector3 viewportPos = new(0.05f, 0.95f, safeDistance);
        transform.position = cam.ViewportToWorldPoint(viewportPos);
        transform.localScale = Vector3.one * scale;
    }

    public static void loseLife()
    {
        if (lives > 1) text.text = "Lives: " + --lives;
        else gameOver();
    }

    private static void gameOver()
    {
        
    }
}
