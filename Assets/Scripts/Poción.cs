using UnityEngine;

public class Poción : MonoBehaviour
{
    private int Curación = 1;
    void Start()
    {
        
    }

    void Update()
    {
        
    }
    public void Curar (Health health)
    {
        //Health health = GetComponent <Health>();
        health.Curarse(Curación);
    }

}
