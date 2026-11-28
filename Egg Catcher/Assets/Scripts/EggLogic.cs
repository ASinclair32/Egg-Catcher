using UnityEngine;

public class EggLogic : MonoBehaviour
{
    //How much score the egg gives
    public int score = 0;
    //How fast the egg will rotate
    public float rotateSpeed = 0f;
    //How fst the egg will fall
    public float fallSpeed = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        //move the egg downwards on the y-axis
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        //Rotate the egg around its z-axis
        transform.Rotate(0f,0f,rotateSpeed *  Time.deltaTime);
    }
}
