using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class TugOfWar : MonoBehaviour
{

    public float playerScore;
    public float computerScore;
    public GameObject item;

    public TMP_Text playerScoreText;
    public TMP_Text computerScoreText;
    public TMP_Text winnerText;

    public GameObject replayButton;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerScore = 0;
        computerScore = 0;

        playerScoreText.text = playerScore.ToString();
        computerScoreText.text = computerScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(0.01f, 0);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            transform.position -= new Vector3(1f, 0);
        }

        if (item.transform.position.x < -6)
        {
            playerScore += 1;
            playerScoreText.text = playerScore.ToString();
            transform.position = new Vector3(0, 0);
        }

        if (item.transform.position.x > 6)
        {
            computerScore += 1;
            computerScoreText.text = computerScore.ToString();
            transform.position = new Vector3(0, 0);
        }

        if (playerScore >= 3)
        {
            winnerText.text = "Emma Frost Adopted Jeff";
            Destroy(item);
            replayButton.SetActive(true);
        }

        if (computerScore >= 3)
        {
            winnerText.text = "Deadpool Adopted Jeff";
            Destroy(item);
            replayButton.SetActive(true);
        }
    }
}
