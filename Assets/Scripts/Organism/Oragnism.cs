using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Orgnasim : MonoBehaviour
{
    IChemicalStrategy influenceChemical;
    IChemicalStrategy consumedChemical;
    List<GameObject> chemicalsInRange = new List<GameObject>();

    public static Action<IChemicalStrategy, GameObject, GameObject> onConsume;

    [SerializeField] float size = 1;
    public GenePool genePool;

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        transform.localScale *= 1 +(size * 0.1f);
    }

    #region Cached Values
    float currentDistance;
    GameObject closestChemical;
    Rigidbody2D rb2D;
    #endregion

    void FixedUpdate()
    {
        influenceChemical?.ChemicalFunction(transform,rb2D);
    }

    public void IncreaseSize()
    {
        size += 1;
        transform.localScale = transform.localScale * 1.1f;
        //test
        Debug.Log(size);
    }

    public float GetOrganismSize()
    {
        return size;
    }

    void DetermineClosestChemical()
    {
        if(chemicalsInRange.Count <= 0)
        { 
            influenceChemical = null; 
            return;
        }

        currentDistance = 10000;
        foreach(GameObject obj in chemicalsInRange)
        {
            if (genePool.interactableChemicals.Contains(obj.GetComponent<IChemicalStrategy>().currentChemical) || obj == null)
            {
                continue;
            }

            if(Vector2.Distance(transform.position,obj.transform.position) < currentDistance)
            {
                currentDistance = Vector2.Distance(transform.position,obj.transform.position);
                closestChemical = obj;
            }
        }
        influenceChemical = closestChemical?.GetComponent<IChemicalStrategy>();
    }

 // SAME SIZE NOT HANDLED
    void ConsumeOrganism(Orgnasim orgnasim)
    {
        if(orgnasim.GetOrganismSize() < size)
        {
            Destroy(orgnasim.gameObject);
            IncreaseSize();
        } 
    }

    void ConsumeChemical(IChemicalStrategy chemicalStrategy, GameObject chemical)
    {
        influenceChemical = null;
        onConsume?.Invoke(chemicalStrategy, this.gameObject, chemical);
    }



    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Chemical"))
        {
            consumedChemical = collision.gameObject.GetComponent<IChemicalStrategy>();
            if (!genePool.interactableChemicals.Contains(consumedChemical.currentChemical))
            {
                ConsumeChemical(consumedChemical, collision.gameObject);
            }
        }

        if (collision.gameObject.CompareTag("Organism"))
        {
            Orgnasim orgnasim = collision.gameObject.GetComponent<Orgnasim>();
            ConsumeOrganism(orgnasim);
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Chemical"))
        {
            chemicalsInRange.Add(collision.gameObject);   
        }
    }

    void OnTriggerStay2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("Chemical"))
        {
            DetermineClosestChemical();
        }
    }

    void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Chemical"))
        {
            chemicalsInRange.Remove(collision.gameObject);
            if(chemicalsInRange.Count <= 0)
            { 
                influenceChemical = null; 
            }
        }
    }
}
