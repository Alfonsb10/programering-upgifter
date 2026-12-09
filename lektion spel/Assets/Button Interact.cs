using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class Buttoninteract : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private LayerMask mask;
    [SerializeField] private float MAX;
    [SerializeField] private Vector3 Pos;
    private bool pressed = false;
    [SerializeField] private float DoorSpeed;



    void Update()
    {
        bool input = controls.action.WasPressedThisFrame();
        if (input && Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, MAX, mask)) 
        {

            //Destroy(hit.transform.gameObject);
            GameObject Door = GameObject.FindGameObjectWithTag("Door");
            if (Door != null && pressed == false)
            {
                //Destroy(Door);
                //Vector3.Lerp(Door.transform.position, Door.transform.position + Pos, DoorSpeed);
                Door.transform.position += Pos;
                pressed = true;
            } else if (pressed == true)
            {
                //Vector3.Lerp(Door.transform.position, Door.transform.position - Pos, DoorSpeed);
                Door.transform.position -= Pos;
                pressed = false; 
            }

                Debug.Log("hit button");
            

        }
        
    }
}
