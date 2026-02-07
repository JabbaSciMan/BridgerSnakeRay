using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    void Update()
    {   
        Vector3 mouseScreenPosition = Input.mousePosition; // Gets the mouse position in screen space
        Vector3 mouseWorldPosition = Camera.main.ScreenToWorldPoint(mouseScreenPosition); // Converts the screen position to world coordinates
        mouseWorldPosition.z = 0; // Set the Z position to 0,its 0 since its a 2d project and z axis isnt too important for this
        transform.position = mouseWorldPosition; // Updates the crosshair's position to the mouse's world position  
    }
}
