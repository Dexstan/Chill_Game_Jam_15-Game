using UnityEngine;

public class Chemical_MoveToward : MonoBehaviour, IChemicalStrategy
{

    [SerializeField] float potency = 100;
    Vector2 moveDirection;

    public void ChemicalFunction(Transform transform)
    {
        moveDirection = this.transform.position - transform.position;
        transform.GetComponent<Rigidbody2D>().AddForce(moveDirection.normalized * potency * Time.deltaTime , ForceMode2D.Force);
    }

    public void ChemicalConsumeFunction(Transform transform)
    {
        transform.GetComponent<Rigidbody2D>().AddForce(moveDirection.normalized * potency/2 * Time.deltaTime , ForceMode2D.Impulse);
    }
}
