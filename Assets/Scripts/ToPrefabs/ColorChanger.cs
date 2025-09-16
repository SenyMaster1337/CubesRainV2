using UnityEngine;

public class ColorChanger : MonoBehaviour
{
    public void SetColor(Renderer renderer)
    {
        if (renderer.TryGetComponent(out Cube cube))
        {
            if (renderer.material.color == Color.white)
            {
                renderer.material.color = UnityEngine.Random.ColorHSV();
            }
            else
            {
                renderer.material.color = Color.white;
            }
        }
        else
        {
            renderer.material.color = Color.black;
        }
    }

    public void SetDefaultColor(Renderer renderer)
    {
        renderer.material.color = Color.white;
    }
}
