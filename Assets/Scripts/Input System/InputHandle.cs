using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandle : MonoBehaviour
{

    [SerializeField] GameObject moveChemical;
    [SerializeField] GameObject awayChemical;

    Camera cam;
    Vector3 mousePostion;
    Vector3 mouseWorldPostion;

    void Awake()
    {
        cam = Camera.main;
    }

    //Class to be expanded Test Setup
    public void SpawnChemical(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Instantiate(moveChemical, GetMousePostion(), quaternion.identity);
        }
    }

    public void AwayChemcial(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Instantiate(awayChemical, GetMousePostion(), quaternion.identity);
        }
    }


    Vector3 GetMousePostion()
    {
        mousePostion = Mouse.current.position.ReadValue();
        mouseWorldPostion = cam.ScreenToWorldPoint(mousePostion);
        mouseWorldPostion.z = 0f;
        return mouseWorldPostion;
    }
}
