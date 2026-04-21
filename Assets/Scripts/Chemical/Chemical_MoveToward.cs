using UnityEngine;

public class Chemical_MoveToward : MonoBehaviour, IChemicalStrategy
{

    [SerializeField] float influencePotency = 100;
    [SerializeField] float consumptionPotency = 50;
    Vector2 moveDirection;
    Chemcials IChemicalStrategy.currentChemical { get => Chemcials.Move_Toward; set => throw new System.NotImplementedException(); }

    public void ChemicalFunction(Transform transform, Rigidbody2D rigidbody2D)
    {
        moveDirection = this.transform.position - transform.position;
        rigidbody2D.AddForce(moveDirection.normalized * influencePotency * Time.deltaTime , ForceMode2D.Force); //Optimizuj
    }

    public void ChemicalConsumeFunction(Transform transform)
    {
        transform.GetComponent<Rigidbody2D>().AddForce(moveDirection.normalized * consumptionPotency * Time.deltaTime , ForceMode2D.Impulse);
    }
}
