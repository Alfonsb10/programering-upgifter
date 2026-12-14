using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.PlayerLoop;

public class Player_Controller_Movement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private InputActionReference controls;
    [SerializeField] private CharacterController characterController;

    [Header("Settings")]
    [SerializeField] private float speed;
    [SerializeField] private bool bounce;


    // Update is called once per frame
    void Update()
    {
        Vector2 input = controls.action.ReadValue<Vector2>();
        input *= speed * Time.deltaTime;

        Vector3 motion = (transform.forward * input.y) + (transform.right * input.x);

        characterController.Move(motion);
    }
    
}