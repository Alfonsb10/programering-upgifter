using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Buttoninteract : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private LayerMask mask;
    [SerializeField] private float MAX;
    [SerializeField] private Vector3 Pos;
    private GameObject Door;
    private Vector3 openPos;
    private Vector3 closedPos;
    private Vector3 gotoPos;


    private bool pressed = false;
    [SerializeField] private float DoorSpeed;


    [SerializeField] private Vector3 buttonGoIn;
    [SerializeField] private float buttonSpeed;

    private Transform buttonTransform;
    private Vector3 buttonStartPos;
    private Vector3 buttonTargetPos;


    private void Start()
    {
        Door = GameObject.FindGameObjectWithTag("Door");

        if (Door != null)
        {
            closedPos = Door.transform.position;
            openPos = closedPos + Pos;
            gotoPos = closedPos;
        }
    }
    void Update()
    {
        bool input = controls.action.WasPressedThisFrame();
        if (input && Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, MAX, mask)) 
        {
            if (Door != null)
            {
                pressed = !pressed;
                gotoPos = pressed ? openPos : closedPos;
                Debug.Log("hit button");

                if (buttonTransform == null)
                {
                    buttonTransform = hit.transform;
                    buttonStartPos = buttonTransform.localPosition;
                }
                buttonTargetPos = buttonStartPos + buttonGoIn;
            }
            if (Door == null) Debug.Log("door null :(");
                
            
            
        }
        if (Door != null)
        {
            Door.transform.position = Vector3.MoveTowards(Door.transform.position, gotoPos, DoorSpeed * Time.deltaTime);
        }
        if (buttonTransform != null)
        {
            buttonTransform.localPosition = Vector3.MoveTowards(buttonTransform.localPosition, buttonTargetPos, buttonSpeed * Time.deltaTime);

            if (Vector3.Distance(buttonTransform.localPosition, buttonTargetPos) < 0.01)
            {
                buttonTargetPos = buttonStartPos;
            }
        }

    }
}
