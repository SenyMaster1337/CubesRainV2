using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    Color _defaultAlphaColor;

    public Renderer SetWhiteMaterial(Renderer renderer)
    {
        renderer.material.color = UnityEngine.Random.ColorHSV();

        return renderer;
    }

    public Renderer SetBlackMaterial(Renderer renderer)
    {
        renderer.material.color = Color.black;

        return renderer;
    }

    public Renderer SetDefaultMaterial(Renderer renderer)
    {
        renderer.material.color = Color.white;

        return renderer;
    }
}
