using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Beangomove : MonoBehaviour
{

    [SerializeField] private InputActionReference controls;
    [SerializeField] private float speeeeed;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 input = controls.action.ReadValue<Vector2>();   
        
        transform.Translate( Time.deltaTime * speeeeed * input.x, 0, Time.deltaTime * speeeeed * input.y);
    }
}
