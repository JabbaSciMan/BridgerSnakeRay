using System.Security.Cryptography;
using UnityEngine;

public class Followspecial : MonoBehaviour
{


    public Transform targetspec;
    public Transform targetbspec;
    public float speedspec = 20f;
    public float leveragespec = 2f;
    private bool toggle = false;


    void Update() //this is the same as the follow script,just with a toggle
    {
        toggle = (Input.GetKeyDown(KeyCode.Tab) && !toggle) ? true :
            (Input.GetKeyDown(KeyCode.Tab) && toggle) ? false : toggle;
        if (toggle)
        {
            float levsqr = leveragespec * leveragespec;
            Vector3 distance = targetspec.position - transform.position;
            float distancesqr = distance.sqrMagnitude;
            Vector3 distanceb = targetbspec.position - transform.position;
            float distancebsqr = distanceb.sqrMagnitude;
            transform.position += (distancesqr > levsqr) ? (distance.normalized * speedspec * Time.deltaTime) :
                (distancesqr < (levsqr - 0.05f) ? -(distance.normalized * speedspec * Time.deltaTime) : Vector3.zero);
            transform.position -= (distancebsqr < (levsqr * 2f)) ? (distanceb.normalized * speedspec * Time.deltaTime) : Vector3.zero;
        }
    }
}