using UnityEngine;
using UnityEngine.InputSystem;

public class Buttoninteract : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private LayerMask mask;
    [SerializeField] private float MAX;
    [SerializeField] private Vector3 Pos;
    private bool pressed = false;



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
                Door.transform.position += Pos;
                pressed = true;
            } else if (pressed == true)
            {
                Door.transform.position -= Pos;
                pressed = false; 
            }

                Debug.Log("hit button");
            

        }
        
    }
}
