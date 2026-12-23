using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Tile : MonoBehaviour
{

    private string status = "OFF";

    private Material lightMaterial;

    void Awake()
    {
        lightMaterial = GetComponent<Renderer>().material;
        lightMaterial.DisableKeyword("_EMISSION");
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
        lightMaterial.EnableKeyword("_EMISSION");
        if (danger)
        {
            lightMaterial.SetColor("_EmissionColor", Color.red);
            status = "ON_DANGER";
        }
        else
        {
            Color colour;
            do
            {
                colour = Random.ColorHSV();
                colour.a = 1f;
            } while (colour.r > 0.6f || (colour.g < 0.8f && colour.b < 0.8f));
            lightMaterial.SetColor("_EmissionColor", colour);
            status = "ON_SAFE";
        }
        
    }

    public void off()
    {
        lightMaterial.DisableKeyword("_EMISSION");
        lightMaterial.SetColor("_BaseColor", Color.black);
        status = "OFF";
    }

    public bool isOff() {return status == "OFF";}
    public bool isOnAndSafe() {return status == "ON_SAFE";}
    public bool isOnAndDanger() {return status == "ON_DANGER";}
}
