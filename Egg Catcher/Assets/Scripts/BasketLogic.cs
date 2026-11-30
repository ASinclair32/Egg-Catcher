using UnityEngine;

public class BasketLogic : MonoBehaviour
{
    //This is the variable for how fast the basket moves
    public float moveSpeed = 5f;

    //Variable for holding the rigidbody
    private Rigidbody2D rb;

    //The gamemanger script
    private GameManager gameManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Referencing the rigidbody attached to the basket 
        rb = GetComponent<Rigidbody2D>();

        //gets the GameManager scriptfrom the first object in heiracrhcy with the gamecontroller tag
        gameManager = GameObject.FindGameObjectWithTag("GameController").GetComponent<GameManager>();
    }

    // Update is called once per frame
    void Update()
    {
        float moveInput = 0f;

        if (Input.GetKey(KeyCode.A))
        {
            moveInput = -1f;
        }
        else if (Input.GetKey(KeyCode.D))
        {
            moveInput = 1f;
        }



        Vector2 newVelocity = new Vector2(moveInput * moveSpeed, rb.linearVelocity.y);



        rb.linearVelocity = newVelocity;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Egg")
        {
            Debug.Log("I have hit an egg");

            //This adds the score of the hit egg, to the score held in the gamemanager
            gameManager.score += collision.GetComponent<EggLogic>().score;

            //destorys the egg that hit the basket
            Destroy(collision.gameObject);
        }
    }
}
