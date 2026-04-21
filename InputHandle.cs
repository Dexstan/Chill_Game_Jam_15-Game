using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandle : MonoBehaviour
{

    InputAction mouse;
    Vector2 mousePostion;

    // Update is called once per frame
    void Update()
    {
        mousePostion = mouse.ReadValue<Vector2>();
    }

    public Vector2 GetMouseWorldPostion()
    {
        return mousePostion;
    }
}
