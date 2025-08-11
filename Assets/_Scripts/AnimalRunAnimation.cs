using UnityEngine;

public class AnimalRunAnimation : MonoBehaviour
{

    private GameObject gameManagerObject;
    private GameManager gameManagerScript;
    private Animator animalAnimator;

    void Start()
    {
        gameManagerObject = GameObject.Find("GameManager");
        gameManagerScript = gameManagerObject.GetComponent<GameManager>();
        animalAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        StopRunningAnimation();
    }

    void StopRunningAnimation()
    {
        if (!gameManagerScript.GetIsGameActive())
        {
            animalAnimator.speed = 1;
        }
    }
}
