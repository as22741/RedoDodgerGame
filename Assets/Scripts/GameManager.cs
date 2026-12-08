using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public GameObject bounceObj;
    public Transform[] targets;
    
    //sounds
    public AudioSource crashSound;
    public AudioSource victorySound;
    public AudioSource awSound;
    
    //score Text:
    public TMP_Text scoreText;
    public TMP_Text highScore1Text;
    public TMP_Text highScore2Text;
    public TMP_Text highScore3Text;
    public TMP_Text highScore4Text;
    public TMP_Text highScore5Text;
    
    int score;
    int highScore1;
    int highScore2; 
    int highScore3;
    int highScore4;
    int highScore5; //I know how to make the array, but not how to code the logic for the structuring of the leaderboard
                    //So I shall stick to this for now
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CreateHazards();
        //crashSound = GetComponent<AudioSource>();
        //victorySound = GetComponent<AudioSource>();
        //awSound = GetComponent<AudioSource>(); //don't seem to need these
    }

    void CreateHazards()
    {
        for (int i = 0; i < 5; i++)
        {
            Vector3 newPosition = Vector3.zero;
            newPosition.x = Random.Range(-9, 9);
            newPosition.y = Random.Range(-5, 5);
            GameObject newObj = Instantiate(bounceObj, newPosition, Quaternion.identity);

            int randomNum = Random.Range(0, 2);

            newObj.GetComponent<Hazard>().moveToObj = targets[randomNum];
        }
    }

    // Update is called once per frame
    void Update()
    {
       
    }

    public void GameOver()
    {
        Leaderboard(score);
        crashSound.Play();
        awSound.Play();
        score = 0;
        scoreText.text = score.ToString();
    }
    
    public void AddPoint()
    {
        score++;
        scoreText.text = score.ToString();
        victorySound.Play();
    }
    
//we only call Leaderboard when the player actually dies
    void Leaderboard(int score)
    {
        if (score > highScore1)
        {
            highScore5 = highScore4;
            highScore4 = highScore3;
            highScore3 = highScore2;
            highScore2 = highScore1;
            highScore1 = score;
        }
        else if (score > highScore2)
        {
            highScore5 = highScore4;
            highScore4 = highScore3;
            highScore3 = highScore2;
            highScore2 = score;
        }		
        else if (score > highScore3)
        {
            highScore5 = highScore4;
            highScore4 = highScore3;
            highScore3 = score;
        }
        else if (score > highScore4)
        {
            highScore5 = highScore4;
            highScore4 = score;
        }
        else if (score > highScore5)
        {
            highScore5 = score;
        }
        highScore1Text.text = highScore1.ToString();
        highScore2Text.text = highScore2.ToString();
        highScore3Text.text = highScore3.ToString();
        highScore4Text.text = highScore4.ToString();
        highScore5Text.text = highScore5.ToString();
    }
}
