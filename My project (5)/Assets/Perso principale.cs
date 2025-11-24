using Unity.VisualScripting;
using UnityEngine;

public class Persoprincipale : MonoBehaviour
{
    public float Speed = 0.5f;                                     //vitesse
    public Transform Gobelin;
    public Transform Squelette;
    public float attackrange = 5f;                                  //distance attaque
    public int damage = 15;                                            //d�gat
    public int HP = 100;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {




    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKey(KeyCode.LeftArrow))                                                         //direction gauche
        {

            transform.Translate(new Vector3(1, 0, 0) * Time.deltaTime * Speed);
        }
    }
}