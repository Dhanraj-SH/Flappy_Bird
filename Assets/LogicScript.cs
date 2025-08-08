using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class LogicScript : MonoBehaviour
{
    public int playerScore;
    public Text scoreText;
    public GameObject gameOverScreen;
    public BirdScript birdLife;
    public AudioSource scoreGainedSFX;
    void Start()
    {
        birdLife = GameObject.FindGameObjectWithTag("BirdIsAlive").GetComponent<BirdScript>();
    }

    [ContextMenu("Increse Score")]
    public void addScore(int scoretobeadded)
    {
        if (birdLife != null && birdLife.birdIsAlive)
        {
            playerScore += scoretobeadded;
            scoreText.text = playerScore.ToString();
            if (scoreGainedSFX != null)
            {
                scoreGainedSFX.Play();
            }
        }
    }

    public void restartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void gameOver()
    {
        if (!birdLife.birdIsAlive) return;
        gameOverScreen.SetActive(true);
        birdLife.birdIsAlive = false;
        birdLife.playingSound();
    }
}
