
using UnityEngine;

public interface IChemicalStrategy
{
    Chemcials currentChemical { get; set; }
    void ChemicalFunction(Transform transform, Rigidbody2D rigidbody2D);
    void ChemicalConsumeFunction(Transform transform);
}
