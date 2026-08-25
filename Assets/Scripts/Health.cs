using UnityEngine;

public class Health : MonoBehaviour
{
    private int Vida = 10;
    public bool PuedeCurarse;
    public bool PuedeRecibirDaño;

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void RecibirDaño(int Daño)
    {
        Vida -= Daño;
        if (Vida < 0)
        {   Vida = 0;
            PuedeRecibirDaño = false;  
        }
        else { PuedeRecibirDaño = true; }
    }

    public void Curarse(int Curación)
    {
        Poción pocion = GetComponent<Poción>();

        if ((Vida < 0) || (Vida > 10))
        {
            PuedeCurarse = false;
        }
        else
        {
            PuedeCurarse = true;
            Vida += pocion.Curación;
        }
    }
}
