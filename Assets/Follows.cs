using System.Security.Cryptography;
using UnityEngine;

public class Follows : MonoBehaviour
{


    public Transform target;
    public Transform targetb;
    public float speed = 20f;
    public float leverage = 2f;


    void Update()
    {
        float levsqr = leverage * leverage; 
        Vector3 distance = target.position - transform.position;
        float distancesqr = distance.sqrMagnitude;
        //this script uses squared magnitudes and leverages to ease up on processing as square roots are pretty taxing on the pc
        Vector3 distanceb = targetb.position - transform.position;
        float distancebsqr = distanceb.sqrMagnitude;

        transform.position += (distancesqr > levsqr) ? (distance.normalized * speed * Time.deltaTime) : //this part moves the Game object forward if past the leverage
            (distancesqr < (levsqr - 0.05f) ? -(distance.normalized * speed * Time.deltaTime): Vector3.zero); // this move it away if too close,or not if nothing is true
        transform.position -= (distancebsqr < (levsqr * 1.5f)) ? (distanceb.normalized * speed * Time.deltaTime) : Vector3.zero;
        transform.position = distancesqr > (levsqr * 10) ? target.position : transform.position; // the same with this just for targetB instead for a smoother turn
    }
}
