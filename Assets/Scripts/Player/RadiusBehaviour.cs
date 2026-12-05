using UnityEngine;

public class RadiusBehaviour : MonoBehaviour
{
    [SerializeField] GameObject spirit;
    [SerializeField] Transform player;
    GameObject target;

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.CompareTag("Enemy"))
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

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col == null) return;
        if (col.gameObject == target)
        {
            spirit.GetComponent<SpiritBehaviour>().ResumeFollow();
        }
    }

    void Update()
    {
        transform.position = player.position;
    }
}
