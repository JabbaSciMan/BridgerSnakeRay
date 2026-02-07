using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEngine;
public class Movement : MonoBehaviour
{

    private float vertspeed = 0f;
    private float horizonspeed = 0f;



    void Update()
    {

        vertspeed = (Input.GetKey(KeyCode.W)) ? 8f :
            (Input.GetKey(KeyCode.S)) ? -8f : 0f; //uses terneraries for seting the movespeed up/down if true
        horizonspeed = (Input.GetKey(KeyCode.D)) ? 8f :
            (Input.GetKey(KeyCode.A)) ? -8f : 0f; // same here just right/left

        if (vertspeed != 0f || horizonspeed != 0f)
        {
            transform.position += new Vector3(horizonspeed, vertspeed, 0) * Time.deltaTime;
            float angle = Mathf.Atan2(vertspeed, horizonspeed) * Mathf.Rad2Deg; // Calculate the angle(in euler)
            quaternion quatangle = quaternion.Euler(0f, 0f, angle); // converts the euler angle into a quaternion
            transform.rotation = Quaternion.Slerp(transform.rotation, quatangle, 5f * Time.deltaTime); // rotates the player's head to where they're going,a bit buggy)
        }
        
        
    }
}
