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
            Color colour = Random.ColorHSV();
            while (colour.r > 0.6 || (colour.g < 0.8 && colour.b < 0.8)) colour = Random.ColorHSV();
            colour.a = 1;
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
