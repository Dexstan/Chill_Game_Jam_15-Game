using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "GenePool", menuName = "Scriptable Objects/GenePool")]
public class GenePool : ScriptableObject
{
    public OrgansimType organsimType;
    public ChemicalType[] ignoreChemicals;
    [Header("Size Scaling")]
    public float symbiosisScaleFactor = 1;
    [Range(0,1)]
    public float scaleMultiplier = 0.1f;
    public float maxSize = 2;
    [Range(0,1)]
    public float scaleLarpSpeed = 0.5f;

    public float rotationSpeed = 20f;
    public float chemicalDetectionArea = 1.5f;

    public bool FilterChemical(ChemicalType _chemicalType)
    {
        if (ignoreChemicals.Contains(_chemicalType))
        {
            return false;
        }

        return true;
    }
}
