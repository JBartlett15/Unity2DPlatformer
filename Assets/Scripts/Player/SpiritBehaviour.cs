using UnityEngine;
using UnityEngine.InputSystem;

public class SpiritBehaviour : MonoBehaviour
{
    [SerializeField] Transform playerPoint;   
    
    [SerializeField] GameObject player;
    [SerializeField] GameObject radius;
    [SerializeField] float speed;

    public Controls controls;
    private InputAction interact;

    DistanceJoint2D hook;
    public bool followingPlayer = true;

    [SerializeField] GameObject target;
    [SerializeField] InteractType interactType;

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
            //print("Interact: " + interactType);

            if (interactType == InteractType.Enemy)
            {
                target.SetActive(false);
                radius.GetComponent<RadiusBehaviour>().CheckTarget();
            }
            else if (interactType == InteractType.Swing)
            {
                hook.enabled = true;
                hook.connectedAnchor = target.transform.position;
            }
        }                

        if (interact.WasReleasedThisFrame())
        {
            if (interactType == InteractType.Swing)
            {
                hook.enabled = false;
            }
        }
    }

    public void NewTarget(GameObject nTarget, InteractType type)
    {        

        if (target != null) return;
        //print("New target");
        target = nTarget;
        interactType = type;
        followingPlayer = false;
    }

    public void ResumeFollow()
    {        
        target = null;
        followingPlayer = true;
        interactType = InteractType.None;
    }

    void Start()
    {
        hook = player.GetComponent<DistanceJoint2D>();
        ResumeFollow();
    }

    void OnTriggerEnter2D(Collider2D col)
    {
        if(interactType == InteractType.Collectible && target == col.gameObject)
        {
            target.SetActive(false);
            player.GetComponent<ScoreManager>().ScoreChange(100);
            ResumeFollow();
        }
    }
}

public enum InteractType
{
    Enemy,
    Swing,
    Collectible,
    None
}