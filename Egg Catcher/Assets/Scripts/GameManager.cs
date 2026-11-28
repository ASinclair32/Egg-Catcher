using UnityEngine;

public class GameManager : MonoBehaviour
{
    //The score for the current session
    public int score = 0;
    //The max time the game can play
    public float endGameTimerMax = 60f;
    //The current time remaining
    public float endGameTimerCurrent;

    //Max and min time between eggs
    public float eggTimerMax = 5f;
    public float eggTimerMin = 2f;
    //The current time between eggs
    public float eggTimerCurrent;

    //An Array of different eggs to spawn from
    public GameObject[] theEggs;

    //min and max boundarys for X to spawn
    private float minX, maxX;

    //Position to spawn on y-axis for eggs
    private float spawnY;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
