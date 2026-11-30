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
        //calculate the min and max X bounds using the camera
        //These values represent the bottome left and bottom right of the screen
        Vector3 leftBound = Camera.main.ViewportToWorldPoint(new Vector3(0, 0, 0));
        Vector3 rightBound = Camera.main.ViewportToWorldPoint(new Vector3(1, 0, 0));

        //Get the upper bounds of the camera
        Vector3 topBound = Camera.main.ViewportToWorldPoint(new Vector3(0, 1, 0));

        //Assign our minX and maxX values the X value derived from the camera
        minX = leftBound.x;
        maxX = rightBound.x;

        //Assign our Y spawn point
        spawnY = topBound.y;

        //sets our eggTimer to minimun possible spawn time to start
        eggTimerCurrent = eggTimerMax;

        //sets our EndGameTimer to start position
        endGameTimerCurrent = endGameTimerMax;
    }

    // Update is called once per frame
    void Update()
    {
        //reduces or timers
        eggTimerCurrent -= Time.deltaTime;
        endGameTimerCurrent -= Time.deltaTime;

        //if its time for an egg to spawn
        if (eggTimerCurrent <= 0)
        {
            SpawnEgg();
        }

    }

    public void SpawnEgg()
    {
        //resets egg timer to a point between max and min values
        eggTimerCurrent = Random.Range(eggTimerMin, eggTimerMax);

        //sets a random range in X-axis
        float randomX = Random.Range(minX, maxX);

        //creates a point for egg to spawn at
        Vector3 spawnPosition = new Vector3(randomX, spawnY, 0);

        //spawn a random egg between the max and min egg ranges
        Instantiate(theEggs[Random.Range(0,theEggs.Length)], spawnPosition, Quaternion.identity);
    }
}
