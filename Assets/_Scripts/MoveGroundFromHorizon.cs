using UnityEngine;

public class MoveGroundFromHorizon : MonoBehaviour
{
    private GameManager gameManagerScript;
    private float groundWidth;

    void Start()
    {
        gameManagerScript = GameObject.Find("GameManager").GetComponent<GameManager>();

        groundWidth = GetComponent<BoxCollider>().size.x * transform.localScale.x;
    }

    void Update()
    {
        if (!gameManagerScript.GetGameOver() && gameManagerScript.GetIsGameActive())
        {
            transform.Translate(Vector3.left * gameManagerScript.GetHorizonSpeed() * Time.deltaTime);

            if (transform.position.x < -groundWidth)
            {
                transform.position += new Vector3(groundWidth * 4f, 0, 0); ;
            }
        }
    }
}
