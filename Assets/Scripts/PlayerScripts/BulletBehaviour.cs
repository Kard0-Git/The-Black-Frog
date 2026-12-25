using UnityEngine;

public class AmmoShootingScript : MonoBehaviour
{
    public float ammo_speed;

    RotatePivot Player_Rotation;
    Rigidbody2D rb;

    void Start()
    {
        //To avoid null exception errors when locating the rotation script 

         rb = GetComponent<Rigidbody2D>();
         MoveAmmo();

    
    }

    void Update()
    {

    }

    
    // move and orientate ammo so it fires in the direction the player is facing
    void MoveAmmo()
    {
        
        //Vector2 dir = Player_Rotation.transform.right;

        //rb.MovePosition(rb.position + transform.right * ammo_speed * Time.fixedDeltaTime);
        rb.linearVelocity = transform.right * ammo_speed;
        
    }


}
