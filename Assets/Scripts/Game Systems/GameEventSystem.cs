using UnityEditor.PackageManager.UI;
using UnityEngine;

public class GameEventSystem : MonoBehaviour
{


    void OnEnable()
    {
        Orgnasim.onConsume += OnConsumeChemical;
    }

    void OnDisable()
    {
        Orgnasim.onConsume -= OnConsumeChemical;
    }

    public void OnConsumeChemical(IChemicalStrategy chemicalStrategy, GameObject sampleObject, GameObject chemicalObject)
    {
        chemicalStrategy.ChemicalConsumeFunction(sampleObject.transform);
        //Start Cooldown or Return the Chemiclas to Inventory
        
        //Placeholder
        Destroy(chemicalObject);
    }
}