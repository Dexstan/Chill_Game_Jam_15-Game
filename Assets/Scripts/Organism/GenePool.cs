using UnityEngine;

[CreateAssetMenu(fileName = "GenePool", menuName = "Scriptable Objects/GenePool")]
public class GenePool : ScriptableObject
{
    public float size;
    public Chemcials[] interactableChemicals;
}
