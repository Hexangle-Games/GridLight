using Unity.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class Tile : MonoBehaviour
{

    private new Material light;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        light = GetComponent<Renderer>().material;
        light.EnableKeyword("_EMISSION");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public static Vector3 pos(int x, int z)
    {
        return new(x, 0.008f, z);
    }

    public void on(bool danger)
    {
        if (danger)
        {
            light.SetColor("_EmissionColor", Color.red);
        }
        else
        {
            Color colour = Random.ColorHSV();
            while (colour.r > 0.5 || (colour.g < 0.5 && colour.b < 0.5)) colour = Random.ColorHSV();
            light.SetColor("_EmissionColor", Random.ColorHSV());
        }
        
    }

    public void off()
    {
        light.SetColor("_EmissionColor", Color.black);
    }
}
