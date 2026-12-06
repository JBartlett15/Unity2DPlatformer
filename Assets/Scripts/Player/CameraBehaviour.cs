using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CameraBehaviour : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] Vector3 offset;
    Vector3 velocity = Vector3.zero;

    [SerializeField] float leftX = 0;
    [SerializeField] float rightX = 100000;

    // Update is called once per frame
    void LateUpdate()
    {
        transform.position = Vector3.SmoothDamp(transform.position, player.position + offset, ref velocity, 0.1f);
        if(transform.position.x  <= leftX) transform.position = new Vector3(leftX, transform.position.y, transform.position.z);
        if(transform.position.x  >= rightX) transform.position = new Vector3(rightX, transform.position.y, transform.position.z); ;
    }
}
