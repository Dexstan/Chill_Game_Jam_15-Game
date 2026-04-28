using System;
using System.Collections;
using JetBrains.Annotations;

//using System.Numerics;
using Microsoft.Unity.VisualStudio.Editor;
using NUnit.Framework;
using Unity.Collections;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class InputHandle : MonoBehaviour
{

    [SerializeField] GameObject currentTool;
    [SerializeField] GameObject[] chemicalsTool;
    [SerializeField] LayerMask unSpawnableLayer;

    private Vector2 Movement;

    public GameObject moveImage;
    public GameObject awayImage; 
    [SerializeField] float cooldownTime = 2f;
    bool canSpawnChemical = true;
    [SerializeField] float CameraSpeed;

    //bool is_held = false;
    //public Grid grid;

    bool isMoving;
    Vector3 moveDirection;
    Camera cam;
    Vector3 mousePostion;
    Vector3 mouseWorldPostion;

    void Awake()
    {
        cam = Camera.main; 
    }

    public void ChangeTool()
    {

        if(currentTool == chemicalsTool[0])
        {
            moveImage.SetActive(false);
            awayImage.SetActive(true);
            currentTool = chemicalsTool[1];
        }
        else
        {
            moveImage.SetActive(true);
            awayImage.SetActive(false);
            currentTool = chemicalsTool[0];
        }
    }

    //Class to be expanded Test Setup
    public void SpawnChemical(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            if (!canSpawnChemical)
            {
                return;
            }

            Collider2D hit = Physics2D.OverlapPoint(GetMousePostion(), unSpawnableLayer);

            if(hit != null)
            {
                return;
            }

            Instantiate(currentTool, GetMousePostion(), quaternion.identity);
            cooldown = StartCoroutine(ChemicalSpawnCooldown());

        }
    }

    public void AwayChemcial(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            RaycastHit2D ray = Physics2D.CircleCast(GetMousePostion(), 0.3f, Vector2.zero);
            if(!ray)
            {
                return;
            }

            if (ray.transform.gameObject.CompareTag("Chemical"))
            {
                Destroy(ray.transform.gameObject);
            }
        }
    }


    Vector3 GetMousePostion()
    {
        mousePostion = Mouse.current.position.ReadValue();
        mouseWorldPostion = cam.ScreenToWorldPoint(mousePostion);
        mouseWorldPostion.z = 0f;
        return mouseWorldPostion;
    }

    Coroutine cooldown;

    IEnumerator ChemicalSpawnCooldown()
    {
        canSpawnChemical = false;
        yield return new WaitForSecondsRealtime(cooldownTime);
        canSpawnChemical = true;
    }

    //public float x1;
    //public float x2;
    //public float y1;
    //public float y2;

    public void Update()
    {
        moveDirection = new Vector3(Movement.x, Movement.y, 0);
        cam.transform.position += moveDirection * CameraSpeed * Time.deltaTime; 

        //grid.transform.position = Mathf.Clamp (grid.transform.position,(x1,y2))
    } 
    
    public void MoveLens(InputAction.CallbackContext context)
    {
        if (context.performed)
        {
            Movement = context.ReadValue<Vector2>();
        }

        if (context.canceled)
        {
            Movement = Vector2.zero;
        }
    }

    /*
    //Trazi odziv iz BoundsCollision skripte koja je na Bounds objektu
    public void HandleCollision (Collision2D collision)
    {
        collided = true;
        Debug.Log(collided);
    }
    */
}
