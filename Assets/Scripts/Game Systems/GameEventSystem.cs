using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using UnityEngine.Assertions.Must;

public class GameEventSystem : MonoBehaviour
{


    void OnEnable()
    {
        Organism.onConsume += OnConsumeChemical;
        Organism.onContact += OnOrganismContact;
    }

    void OnDisable()
    {
        Organism.onConsume -= OnConsumeChemical;
        Organism.onContact -= OnOrganismContact;
    }

    public void OnConsumeChemical(IChemicalStrategy chemicalStrategy, GameObject sampleObject, GameObject chemicalObject)
    {
        chemicalStrategy.ChemicalConsumeFunction(sampleObject.transform);
        //Start Cooldown or Return the Chemiclas to Inventory
        
        //Placeholder
        Destroy(chemicalObject);
    }

    #region NEW HOT STUFF - WOW This is Possible
    public void OnOrganismContact(Organism orgA, Organism orgB)
    {
        var key = GetKey(orgA.genePool.organsimType, orgB.genePool.organsimType);
        if(contactType.TryGetValue(key, out var action))
        {
            action.Invoke(orgA, orgB);
            Debug.Log(action.GetMethodInfo());
        }
    }

    readonly Dictionary<(OrgansimType,OrgansimType), Action<Organism, Organism>> contactType = new ()
     {
        { (OrgansimType.Sample, OrgansimType.Sample), Symbiosis },
        { (OrgansimType.Sample,OrgansimType.Pathogen), Decompose } ,
        { (OrgansimType.Sample,OrgansimType.Mutualist), Autothysis },
        { (OrgansimType.Sample,OrgansimType.Detritivore), Split },
        { (OrgansimType.Pathogen,OrgansimType.Pathogen), Symbiosis },
        { (OrgansimType.Pathogen,OrgansimType.Detritivore), Split },
     };

    (OrgansimType a, OrgansimType b) GetKey(OrgansimType a, OrgansimType b)
    {
        return a < b ? (a, b) : (b, a);
    }
    #endregion

    //Merge Same Types
    static void Symbiosis(Organism orgA, Organism orgB)
    {
        float newSize = orgA.GetOrganismSize() + orgB.GetOrganismSize();
        if(orgA.transform.localScale.x > orgB.transform.localScale.x)
        {
            Destroy(orgB.gameObject);
            orgA.IncreaseSize(newSize, true);
        }
        else
        {
            Destroy(orgA.gameObject);
            orgB.IncreaseSize(newSize, true);
        }
    }

    //Bigger Size Win
    static void Decompose(Organism orgA, Organism orgB)
    {
        float newSizeA = orgA.GetOrganismSize();
        float newSizeB = orgB.GetOrganismSize();
        
        if(newSizeA > newSizeB)
        {
            Destroy(orgB.gameObject);
            orgA.IncreaseSize(newSizeB, false);
            return;
        }

        if (newSizeA < newSizeB)
        {
            Destroy(orgA.gameObject);
            orgB.IncreaseSize(newSizeA, false);
            return;
        } 
        
        if(newSizeA == newSizeB)
        {
            if(orgA.genePool.organsimType == OrgansimType.Sample)
            {
                Destroy(orgA.gameObject);
                orgB.IncreaseSize(newSizeA, false);
                return;
            }
            else
            {
                Destroy(orgB.gameObject);
                orgA.IncreaseSize(newSizeB, false);
            }
        }

    }

    static void Split(Organism orgA, Organism orgB)
    {

    }

    //Mutualist always consumes sample
    static void Autothysis(Organism orgA, Organism orgB)
    {
        if(orgA.genePool.organsimType == OrgansimType.Mutualist)
        {
            float newSize = orgA.GetOrganismSize() + orgB.GetOrganismSize();
            Destroy(orgB.gameObject);
            orgA.IncreaseSize(newSize, true);
        } 
        else
        {
            float newSize = orgA.GetOrganismSize() + orgB.GetOrganismSize();
            Destroy(orgA.gameObject);
            orgB.IncreaseSize(newSize, true);
        }
    }
}