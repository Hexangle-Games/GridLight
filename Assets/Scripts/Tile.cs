using Unity.VisualScripting;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Tile : MonoBehaviour
{

    private string status = "OFF";

    private new Material light;

    void Awake()
    {
        light = GetComponent<Renderer>().material;
        light.DisableKeyword("_EMISSION");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static Vector3 pos(float x, float z)
    {
        return new(x, -4.49f, z);
    }

    public Vector2 getPos()
    {
        return new(transform.position.x, transform.position.z);
    }

    public void on(bool danger)
    {
        light.EnableKeyword("_EMISSION");
        if (danger)
        {
            light.SetColor("_EmissionColor", Color.red);
            status = "ON_DANGER";
        }
        else
        {
            Color colour;
            while ((colour = Random.ColorHSV().WithAlpha(1)) is { r: > 0.6f } or { g: < 0.8f, b: < 0.8f }) {};
            light.SetColor("_EmissionColor", colour);
            status = "ON_SAFE";
        }
        
    }

    public void off()
    {
        light.DisableKeyword("_EMISSION");
        light.SetColor("_BaseColor", Color.black);
        status = "OFF";
    }

    public bool isOff() {return status == "OFF";}
    public bool isOnAndSafe() {return status == "ON_SAFE";}
    public bool isOnAndDanger() {return status == "ON_DANGER";}
}
