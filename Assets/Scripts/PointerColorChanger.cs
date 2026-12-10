using UnityEngine;
using UnityEngine.EventSystems;

public class PointerColorChanger : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public MeshRenderer render;
    public Color enterColor = Color.red;   // 커서를 갖다 댔을 때 (빨간색)
    public Color exitColor = Color.blue;   // 커서를 뗐을 때 (파란색)

    void Start()
    {
        if (render == null)
            render = GetComponent<MeshRenderer>();
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (render != null)
            render.material.color = enterColor;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (render != null)
            render.material.color = exitColor;
    }
}