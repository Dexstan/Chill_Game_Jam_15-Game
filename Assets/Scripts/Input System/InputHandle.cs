using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputHandle : MonoBehaviour
{

    [SerializeField] GameObject spawnObject;

    private Camera cam;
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
            Instantiate(spawnObject, GetMousePostion(), quaternion.identity);
        }
    }

    Vector3 GetMousePostion()
    {
        mousePostion = Mouse.current.position.ReadValue();
        mousePostion.z = Mathf.Abs(cam.transform.position.z);
        mouseWorldPostion = cam.ScreenToWorldPoint(mousePostion);
        mouseWorldPostion.z = 0f;
        return mouseWorldPostion;
    }
}
