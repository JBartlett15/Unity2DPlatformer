using UnityEngine;

public class RadiusBehaviour : MonoBehaviour
{
    [SerializeField] GameObject spirit;
    [SerializeField] Transform player;
    [SerializeField] GameObject target;

    private void OnTriggerEnter2D(Collider2D col)
    {
        //print(col.gameObject.name + " in radius");

        if (target == null)
        {
            if (col.CompareTag("Enemy"))
            {
                target = col.gameObject;
                spirit.GetComponent<SpiritBehaviour>().NewTarget(target, InteractType.Enemy);
            }
            else if (col.CompareTag("HookPoint"))
            {
                target = col.gameObject;
                spirit.GetComponent<SpiritBehaviour>().NewTarget(target, InteractType.Swing);
            }
            else if (col.CompareTag("Collectible"))
            {
                target = col.gameObject;
                spirit.GetComponent<SpiritBehaviour>().NewTarget(col.gameObject, InteractType.Collectible);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (target == null) return;
        if (col.gameObject == target)
        {
            //print(col.gameObject.name + " out of radius");
            spirit.GetComponent<SpiritBehaviour>().ResumeFollow();
            target = null;
        }
    }

    void Update()
    {
        transform.position = player.position;
    }
}
