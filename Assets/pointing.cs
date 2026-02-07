using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UIElements;

public class Pointing : MonoBehaviour
{
    public Transform Target;
    public Transform TargetB;
    private float angle = 0f;
    private quaternion quatangle = Quaternion.identity;
    private bool toggle = false;




    void Update()
    {
        toggle = (Input.GetKeyDown(KeyCode.Tab) && !toggle) ? true : // these are ternaries,they're used inside variables so you dont need a large if-else statement
            (Input.GetKeyDown(KeyCode.Tab) && toggle) ? false : toggle;// and you can seperate them into multiple lines  for easier reading
        if (toggle)
        {
            Vector3 direction = Target.position - transform.position;
            angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            quatangle = Quaternion.Euler(0f, 0f, angle);
            transform.rotation = Quaternion.Slerp(transform.rotation, quatangle, 5f * Time.deltaTime);
        }
        else
        {
            Vector3 direction = transform.position - TargetB.position;
            angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg; //this part gets the angle of the distance line into radians,then converts it to degrees 
            quatangle = Quaternion.Euler(0f, 0f, angle); //this stuff is related to quaternions,its pretty confusing but theres a 3 blue 1 bron video epxlaining how it's used for rotations https://www.youtube.com/watch?v=d4EgbgTm0Bg
            transform.rotation = Quaternion.Slerp(transform.rotation, quatangle, 5f * Time.deltaTime); //a slope interpolation of the quaterion
        }
        
    }
}
