using UnityEngine;
using UnityEngine.InputSystem;

public class Doorinteract : MonoBehaviour
{
    [SerializeField] private InputActionReference controls;
    [SerializeField] private LayerMask mask;
    [SerializeField] private float MAX;



    void Update()
    {
        bool input = controls.action.WasPressedThisFrame();
        if (input && Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, MAX, mask)) 
        {
           
            Destroy(hit.transform.gameObject);
            
            Debug.Log("hit door");

        }
        
    }
}
