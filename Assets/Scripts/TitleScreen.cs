using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class TitleScreen : MonoBehaviour
{

    static TitleScreen instance;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.Confined;

        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        DontDestroyOnLoad(gameObject);
        AudioSource music = GetComponent<AudioSource>();
        music.loop = true;
        music.Play();
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
