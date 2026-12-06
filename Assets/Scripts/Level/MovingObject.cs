using UnityEngine;

public class MovingObject : MonoBehaviour
{
    [SerializeField] Vector3 pointOne;
    [SerializeField] Vector3 pointTwo;
    [SerializeField] float speed = 1;
    bool returning;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        returning = false;
        transform.position = pointOne;
    }

    // Update is called once per frame
    void Update()
    {
        if(returning) transform.position = Vector3.MoveTowards(transform.position, pointOne, Time.deltaTime * speed);
        else if (!returning) transform.position = Vector3.MoveTowards(transform.position, pointTwo, Time.deltaTime * speed);

        if (returning && transform.position == pointOne) returning = false;        
        if (!returning && transform.position == pointTwo) returning = true;        

    }
}
