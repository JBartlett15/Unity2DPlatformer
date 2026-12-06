using UnityEngine;
using System.Collections.Generic;

public class RadiusBehaviour : MonoBehaviour
{
    [SerializeField] GameObject spirit;
    [SerializeField] Transform player;
    [SerializeField] GameObject target;
    [SerializeField] List<GameObject> possibleTargets;


    void Start()
    {
        possibleTargets = new List<GameObject> ();
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if (possibleTargets.Contains(col.gameObject)) return;
        if(col.CompareTag("Enemy") || col.CompareTag("HookPoint") || col.CompareTag("Collectible"))
        {
            possibleTargets.Add(col.gameObject);
            CheckTarget();
        }
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if (col.CompareTag("Enemy") || col.CompareTag("HookPoint") || col.CompareTag("Collectible"))
        {
            print(col.gameObject.name);
            possibleTargets.Remove(col.gameObject);
            CheckTarget();
        }
    }

    public void CheckTarget()
    {
        //print("Checking for a new target");

        spirit.GetComponent<SpiritBehaviour>().ResumeFollow();
        target = null;

        if (possibleTargets.Count > 0)
        {
            var t = possibleTargets[0];

            //print("New target: " + t.name);

            if (t.CompareTag("HookPoint"))
            {
                target = t;
                spirit.GetComponent<SpiritBehaviour>().NewTarget(target, InteractType.Swing);
            }
            else if (t.CompareTag("Collectible"))
            {
                target = t;
                spirit.GetComponent<SpiritBehaviour>().NewTarget(target, InteractType.Collectible);
            }
            else if (t.CompareTag("Enemy"))
            {
                target = t;
                spirit.GetComponent<SpiritBehaviour>().NewTarget(target, InteractType.Enemy);
            }
        }

    }

    void Update()
    {
        //print(possibleTargets.Count);
        transform.position = player.position;
    }
}
