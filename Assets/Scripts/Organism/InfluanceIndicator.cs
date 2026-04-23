using UnityEngine;

public class InfluanceIndicator : MonoBehaviour
{
    void Awake()
    {
        transform.localScale *= transform.GetComponentInParent<Organism>().genePool.chemicalDetectionArea * 2;
    }
}
