using UnityEngine;

public class Enemy : MonoBehaviour
{
    public bool EstaMuerto;
    private int DañoDeAtaque = 2;
    private Health health = new Health();

    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void RecibirDañoEnemigo(int Daño)
    {
        Vida -= Daño;
        OnHit();
        /*
         * 
         * VFX Damage
         * 
         */

        if (Vida < 0) 
        {   Vida = 0;
            EstaMuerto = true;
            Debug.Log("El jugador ha muerto");
        }
    }
    public void OnHit()
    {
        //-> Sistma de partículas de daño
        //-> Sonido de golpe
        //-> Luces
        //-> Shake de cámara
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        Player player = collision.gameObject.GetComponent<Player>();

        if (player != null)
        {
            player.RecibirDañoPlayer(DañoDeAtaque);
        }
    }
}
