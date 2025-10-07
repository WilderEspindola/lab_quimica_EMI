using UnityEngine;
using UnityEngine.UI;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;

public class XRScrollViewHandler : MonoBehaviour
{
    private ScrollRect scrollRect;
    private bool isDragging = false;
    private Vector2 lastPointerPosition;

    void Start()
    {
        scrollRect = GetComponent<ScrollRect>();
    }

    // ✅ CUANDO LA MANO/CONTROLADOR ENTRA AL SCROLL VIEW
    public void OnSelectEntered(SelectEnterEventArgs args)
    {
        isDragging = true;

        // Convertir posición 3D del interactor a posición 2D de UI
        if (args.interactorObject is XRRayInteractor rayInteractor)
        {
            RaycastHit hit;
            if (rayInteractor.TryGetCurrent3DRaycastHit(out hit))
            {
                // Aquí necesitamos convertir la posición 3D a 2D del canvas
                lastPointerPosition = GetPointerPosition();
            }
        }
    }

    // ✅ CUANDO LA MANO/CONTROLADOR SALE DEL SCROLL VIEW
    public void OnSelectExited(SelectExitEventArgs args)
    {
        isDragging = false;
    }

    void Update()
    {
        if (isDragging && scrollRect != null)
        {
            Vector2 currentPointerPosition = GetPointerPosition();
            Vector2 delta = currentPointerPosition - lastPointerPosition;

            // Aplicar el desplazamiento al scroll
            scrollRect.verticalNormalizedPosition += delta.y * 0.1f;
            scrollRect.verticalNormalizedPosition = Mathf.Clamp01(scrollRect.verticalNormalizedPosition);

            lastPointerPosition = currentPointerPosition;
        }
    }

    private Vector2 GetPointerPosition()
    {
        // Esto depende de tu setup de XR - versión simplificada
        return Input.mousePosition; // Para testing, luego adaptas a XR
    }
}