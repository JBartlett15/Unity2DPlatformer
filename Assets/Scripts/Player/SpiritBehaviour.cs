using UnityEngine;
using UnityEngine.InputSystem;

public class SpiritBehaviour : MonoBehaviour
{
    [SerializeField] Transform playerPoint;
    [SerializeField] DistanceJoint2D hook;
    public bool followingPlayer = true;
    [SerializeField] GameObject target;

    [SerializeField] float speed;

    public Controls controls;
    private InputAction interact;


    InteractType interactType;
    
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
            //transform.position = playerPoint.position;
            transform.position = Vector2.Lerp(transform.position, playerPoint.position, Time.deltaTime * speed);
        }
        else
        {
            //transform.position = target.transform.position;
            transform.position = Vector2.Lerp(transform.position, target.transform.position, Time.deltaTime * speed);
        }

        if (interact.WasPressedThisFrame())
        {
            print("Interact: " + interactType);
                        
            if(interactType == InteractType.Enemy)
            {
                target.SetActive(false);
                ResumeFollow();
            }
            else if (interactType == InteractType.Swing)
            {
                hook.enabled = true;
                hook.connectedAnchor = target.transform.position;
            }
        }
        if(interact.WasReleasedThisFrame())
        {
            print("Let go of interact");

            if (interactType == InteractType.Swing)
            {
                ResumeFollow();
            }
        }
    }

    public void NewTarget(GameObject nTarget, InteractType type)
    {
        if (target != null) return;
        target = nTarget;
        interactType = type;
        followingPlayer = false;
    }

    public void ResumeFollow()
    {
        hook.enabled = false;
        target = null;
        followingPlayer = true;
        interactType = InteractType.None;
    }

    void Start()
    {
        ResumeFollow();
    }

}

public enum InteractType
{
    Enemy,
    Swing,
    None
}