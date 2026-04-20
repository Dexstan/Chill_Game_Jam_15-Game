using System;
using System.Collections.Generic;
using UnityEngine;

public class Oragnism : MonoBehaviour
{
    IChemicalStrategy influenceChemical;
    IChemicalStrategy consumedChemical;
    List<GameObject> chemicalsInRange = new List<GameObject>();

    public static Action<IChemicalStrategy, GameObject> onConsume;

    #region Cached Values
    float currentDistance;
    GameObject closestChemical;
    #endregion

    void Update()
    {
        if(chemicalsInRange.Count == 0 && influenceChemical != null)
        {
            influenceChemical = null;
        }
    }

    void FixedUpdate()
    {
        influenceChemical?.ChemicalFunction(transform);
    }

    void DetermineClosestChemical()
    {
        currentDistance = 10000;
        foreach(GameObject obj in chemicalsInRange)
        {
            if(Vector2.Distance(transform.position,obj.transform.position) < currentDistance)
            {
                currentDistance = Vector2.Distance(transform.position,obj.transform.position);
                closestChemical = obj;
            }
        }
        influenceChemical = closestChemical.GetComponent<IChemicalStrategy>();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Chemical"))
        {
            consumedChemical = collision.gameObject.GetComponent<IChemicalStrategy>();
            onConsume?.Invoke(consumedChemical, this.gameObject);
            //Test
            consumedChemical?.ChemicalConsumeFunction(transform);
            Destroy(collision.gameObject);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Chemical"))
        {
            chemicalsInRange.Add(collision.gameObject);
            DetermineClosestChemical();
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Chemical"))
        {
            chemicalsInRange.Remove(collision.gameObject);
            if(chemicalsInRange != null && influenceChemical != null)
            {
                DetermineClosestChemical();
            }
        }
    }
}
