using UnityEngine;
using UnityEngine.InputSystem;

public class ColorChanger : MonoBehaviour
{
    public MeshRenderer render;
    public Color changeColor;
    private Color originColor;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(render == null)
            render = GetComponent<MeshRenderer>();

        if(render !=null)
        {
            originColor = render.material.color;
        }
    }

    public void OnEnter(InputValue value)
    {
        bool pressed = value.isPressed;
        if (pressed)
            render.material.color = changeColor;
        else
            render.material.color = originColor;
    }
}
