using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.XR;
using TMPro;

public class Escribir : MonoBehaviour
{
    [SerializeField] private TMP_Text texto;

    public void AnyButton(InputAction.CallbackContext context)
    {
        string mando = "Desconocido";

        if (context.control.device == XRController.leftHand)
            mando = "Izquierdo";
        else if (context.control.device == XRController.rightHand)
            mando = "Derecho";

        if (context.performed)
        {
            texto.text = $"Botón: {context.control.displayName}\nControl: {context.control.name}\nMando: {mando}";
        }
    }
}