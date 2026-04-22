
using UnityEngine;
public enum ChemicalType { Movement, Test}
public interface IChemicalStrategy
{
    ChemicalType currentChemical { get; }
    void ChemicalFunction(Transform transform, Rigidbody2D rigidbody2D);
    void ChemicalConsumeFunction(Transform transform);
}
