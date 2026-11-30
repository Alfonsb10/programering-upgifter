using System.Runtime.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;

public class Camerarotation : MonoBehaviour
{
    [SerializeField] private Transform playerTransform;
    [SerializeField] private InputActionReference controls;
    [SerializeField] private float rotition;
    [SerializeField] private float cameraspeed;
    Vector2 angles = new Vector2 (0f, 0f);



    void Update()
    {
        Vector2 input = controls.action.ReadValue<Vector2>();
        
        input *= rotition;

        
        angles.y += input.x;
        angles.x -= input.y;
        angles.x = Mathf.Clamp(angles.x, -18, 90);

        Vector3 rotation = new Vector3(angles.x, angles.y, 0f);
        Vector3 PlayerRotation = new Vector3(0f, angles.y, 0f);


        transform.localRotation = Quaternion.Euler(rotation);
        playerTransform.rotation = Quaternion.Euler(PlayerRotation);

        
        transform.position = Vector3.Lerp(transform.position, playerTransform.position, cameraspeed*Time.deltaTime);
        

        

       
    }
}
