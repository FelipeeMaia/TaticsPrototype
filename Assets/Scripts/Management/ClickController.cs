using Tactics.Commands;
using Tactics.Core;
using UnityEngine;
using UnityEngine.InputSystem;

public class ClickController : MonoBehaviour
{
    [SerializeField] CommandManager _commander;

    private void Update()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            SelectObject();
        }
    }

    private void SelectObject()
    {
        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            var objectFound = hit.transform.gameObject;
            var tileFound = objectFound.GetComponent<Tile>();

            if (tileFound)
                _commander.PrepareCommand(tileFound);
        }
    }
}
