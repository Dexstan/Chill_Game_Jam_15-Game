using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "GenePool", menuName = "Scriptable Objects/GenePool")]
public class GenePool : ScriptableObject
{
    public OrgansimType organsimType;
    public ChemicalType[] ignoreChemicals;
    public int symbiosisScaleFactor = 1;
    [Range(0,1)]
    public float scaleMultiplier = 0.1f;
    public float maxSize = 2;

    public bool FilterChemical(ChemicalType _chemicalType)
    {
        if (ignoreChemicals.Contains(_chemicalType))
        {
            return false;
        }

        return true;
    }
}
