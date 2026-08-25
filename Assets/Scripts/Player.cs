using UnityEngine;

public class Player : MonoBehaviour
{
    private Health health = new Health();
    private int DañoMelee = 1;
    void Start()
    {
        
    }

    void Update()
    {
        
    }

    public void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("El nombre es: ..." + collision.gameObject.name);

        //-> A
        collision.gameObject.GetComponent<Enemy>().RecibirDañoEnemigo(DañoMelee);

        //-> B mas segura
        Enemy enemigo = collision.gameObject.GetComponent<Enemy>();
        Poción pocion = collision.gameObject.GetComponent<Poción>();

        if (enemigo != null)
        { 
            enemigo.RecibirDañoEnemigo(DañoMelee);
        }
        if (pocion != null)
        {
            pocion.Curar(health);
        }

        //-> C
        if (collision.gameObject.TryGetComponent<Enemy>(out Enemy enemigo2))
        {
            enemigo2.RecibirDañoEnemigo(DañoMelee);
        }

        else
        {
            Debug.Log("No existe");
        }
    }

    public void RecibirDañoPlayer(int Daño)
    {
       // Health health = GetComponent<Health>();
        health.RecibirDaño(Daño);
    }
}
