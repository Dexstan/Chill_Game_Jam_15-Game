using System;
using System.Collections.Generic;
using UnityEngine;

public enum OrgansimType { Sample, Pathogen, Mutualist, Detritivore }

public class Organism : MonoBehaviour
{
    IChemicalStrategy influenceChemical;
    IChemicalStrategy consumedChemical;
    List<GameObject> chemicalsInRange = new List<GameObject>();

    public static Action<IChemicalStrategy, GameObject, GameObject> onConsume;
    public static Action<Organism, Organism> onContact;

    [SerializeField] float size = 1;
    public GenePool genePool;

    void Awake()
    {
        rb2D = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        ClampOrganismSize();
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

    public void IncreaseSize(float sizeIncrease, bool setSize)
    {
        if (setSize)
        {
            size = sizeIncrease;
        } 
        else
        {
            size += sizeIncrease;
        }

        ClampOrganismSize();
        
    }

    void ClampOrganismSize()
    {
        transform.localScale = new Vector2(
        Mathf.Clamp(transform.localScale.x * genePool.symbiosisScaleFactor + (size * genePool.scaleMultiplier),0,genePool.maxSize), 
        Mathf.Clamp(transform.localScale.y * genePool.symbiosisScaleFactor + (size * genePool.scaleMultiplier),0,genePool.maxSize));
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
            if  (!genePool.FilterChemical(obj.GetComponent<IChemicalStrategy>().currentChemical) || obj == null)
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

            if (genePool.FilterChemical(consumedChemical.currentChemical))
            {
                ConsumeChemical(consumedChemical, collision.gameObject);
            }
        }

        if (collision.gameObject.CompareTag("Organism"))
        {
            if (transform.root.GetInstanceID() > collision.transform.root.GetInstanceID())
                return;
 

            onContact?.Invoke(collision.gameObject.GetComponent<Organism>(), this);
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
