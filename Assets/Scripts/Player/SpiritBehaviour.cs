using UnityEngine;
using UnityEngine.InputSystem;

public class SpiritBehaviour : MonoBehaviour
{
    [SerializeField] Transform playerPoint;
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
            print(interactType);
                        
            if(interactType == InteractType.Enemy)
            {
                target.SetActive(false);
                target = null;
            }
        }
    }

    public void NewTarget(GameObject nTarget, InteractType type)
    {
        target = nTarget;
        interactType = type;
        followingPlayer = false;
    }

    public void ResumeFollow()
    {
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
    None
}