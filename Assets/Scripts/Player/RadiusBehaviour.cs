using UnityEngine;

public class RadiusBehaviour : MonoBehaviour
{
    [SerializeField] GameObject spirit;
    GameObject target;

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.CompareTag("Enemy"))
        {
            target = col.gameObject;
            spirit.GetComponent<SpiritBehaviour>().NewTarget(target.transform);
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col == null) return;
        if (col.gameObject == target)
        {
            spirit.GetComponent<SpiritBehaviour>().ResumeFollow();
        }
    }
}
