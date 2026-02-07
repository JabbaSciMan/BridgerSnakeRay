using UnityEngine;

public class Randpos : MonoBehaviour
{
    public static Randpos instance; 
    private int health = 8;
    private void Start()
    {
        instance = this; // instances are pretty weird but it's basically for letting a script's fuction be called from a different script: https://www.youtube.com/watch?v=rvwybhGfzkU
    }
    void Update()
    {
        if (health <= 0)
        {
            Object.Destroy(gameObject);
        }
    }
    public void Teleport()
    {
        transform.position = new Vector3(Random.Range(-40, 40), Random.Range(-18, 18), 0); // sets the position to a random place within the ranges
        health -= 1;
        Debug.Log(health);
    }
}
