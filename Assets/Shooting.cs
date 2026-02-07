using Unity.VisualScripting;
using UnityEngine;

public class Shooting : MonoBehaviour
{

    private RaycastHit2D rayhit;
    public Transform target;
    private Vector3 distance;
    public float range = 200f;
    public LayerMask layermask;
    public float delay = 2;
    private float delaytime = 0;
    private LineRenderer LR;
    private Vector3 shotspot;
    private bool toggle = false;
    private void Start()
    {
        LR = GetComponent<LineRenderer>(); // gets the linerederer component and asigns it to the variable
        LR.positionCount = 2; //sets how many points are used for the linerenderer(2 for most lines, 3 or more for more complex lines)
    }
    void Update()
    {
        toggle = (Input.GetKeyDown(KeyCode.Tab) && !toggle) ? true : //with if-else statements you have the condition in parenthesis, && is and, || is or
            (Input.GetKeyDown(KeyCode.Tab) && toggle) ? false : toggle;
        if (toggle)
        {
            if (Input.GetKey(KeyCode.Space) && delaytime == 0)
            {
                Rayshot();
                delaytime = 0.001f;
            }
            
        }
        if (delaytime >= delay) { delaytime = 0; } // with if-else statements,you dont need to have the curly brackets on seperate lines,useful for if you do a single line if-else
        else if (delaytime > 0) { delaytime += Time.deltaTime; }

    }
    void Rayshot()
    {
        distance = target.position - transform.position;
        shotspot = transform.position;
        rayhit = Physics2D.Raycast(transform.position, distance.normalized,range, layermask); //this is a raycast,they are useful for a lot of things: groundchecks,lasers,etc: https://www.youtube.com/watch?v=d4EgbgTm0Bg
        if (rayhit)
        {
            Debug.Log(rayhit.collider.name);
            LR.SetPosition(0, shotspot); // this sets the 1st point of the linerender to where the GameObject's position was when shot
            LR.SetPosition(1, rayhit.point);//this sets the 2nd point to where the raycast collides with any collider
            Randpos target = rayhit.transform.GetComponent<Randpos>();
            if (target != null)
            {
                Randpos.instance.Teleport(); //this calls a function of a seperate script from here(check the RandPos script for more info)
            }
            Invoke("laserclear", 0.4f);// invoke lets you call a function after a set time(in seconds)
        }
        else
        {
            Debug.Log("nothing hit");
            LR.SetPosition(0, shotspot);
            LR.SetPosition(1, target.position * range);
            Invoke("laserclear", 0.25f);
        }
    }
    void laserclear()
    {
        LR.SetPosition(0, Vector3.zero); // Vector3.zero is a shorthand for Vector3(0,0,0)
        LR.SetPosition(1, Vector3.zero); // if 2 points for a linerenderer are the same it doesnt render it
    }


}
