using UnityEngine;
using UnityEngine.InputSystem;

public class SpiritBehaviour : MonoBehaviour
{
    [SerializeField] Transform playerPoint;
    public bool followingPlayer = true;
    [SerializeField] Transform target;

    public Controls controls;
    private InputAction interact;

    void Awake()
    {
        controls = new Controls();
    }

    void OnEnable()
    {
        interact = controls.Main.Interact;
        interact.Enable();
    }

    void OnDisable()
    {
        interact.Disable();
    }


    // Update is called once per frame
    void Update()
    {
        if (followingPlayer)
        {
            transform.position = playerPoint.position;
        }
        else
        {
            transform.position = target.position;
        }

        if (interact.WasPressedThisFrame())
        {
            print("interact");
        }
    }

    public void NewTarget(Transform nTarget)
    {
        target = nTarget;
        followingPlayer = false;
    }

    public void ResumeFollow()
    {
        followingPlayer = true;
    }

}
