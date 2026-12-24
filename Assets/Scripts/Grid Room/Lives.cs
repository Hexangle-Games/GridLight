using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(TextMeshPro), typeof(AudioSource))]
public class Lives : MonoBehaviour
{
    [SerializeField] private const float distanceFromCamera = 1.0f;
    [SerializeField] private const float scale = 0.1f; // too lazy to configure it in unity cause it's already so tiny

    private static TextMeshPro text;
    private static int lives = 3;


    private static Camera cam;

    private static AudioSource damageSound;

    void Start()
    {
        resetLives();
        cam = GetComponentInParent<Camera>();
        text = GetComponent<TextMeshPro>();
        damageSound = GetComponent<AudioSource>();
        damageSound.Stop();
        text.text = "Lives: 3";
    }

    void LateUpdate()
    {
        float safeDistance = Mathf.Max(distanceFromCamera, cam.nearClipPlane + 0.05f);
        Vector3 viewportPos = new(0.05f, 0.95f, safeDistance);
        transform.position = cam.ViewportToWorldPoint(viewportPos);
        transform.localScale = Vector3.one * scale;

        text.text = "Lives: " + lives;
    }

    public static void loseLife()
    {
        damageSound.PlayOneShot(damageSound.clip, 10.0f);
        if (lives == 1) gameOver();
        else lives--;
    }

    private static void resetLives()
    {
        lives = 3;
    }

    private static void gameOver()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;
        SceneManager.LoadScene("Game Over");
    }
}
