using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class UIController : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public TetrisManager tetrisManager;
    public GameObject endGamePanel;
    public GameObject startGamePanel;
    public GameObject victoryPanel;
    public Board board;

    public void UIUpdateScore()
    {
        scoreText.text = $"SCORE: {tetrisManager.score}";
    }

    public void UpdateGameOver()
    {
        //If you are in puzzlemode and reach the minimum score, you win!
        if(board.puzzleMode && tetrisManager.score >= 2400)
        {
            victoryPanel.SetActive(tetrisManager.gameOver);
        }
        else
        {
            endGamePanel.SetActive(tetrisManager.gameOver);
        }
            
    }

    public void PlayAgain()
    {
        //tetrisManager.SetGameOver(false);
        board.gameStarted = false;
        startGamePanel.SetActive(true);
    }

    //Hide UI and start game.
    public void HideStartUI()
    {
        startGamePanel.SetActive(false);
        board.gameStarted  = true;
    }

    //Hide both end game UIs.
    public void HideGameOverUI()
    {
        endGamePanel.SetActive(false);
        victoryPanel.SetActive(false);
    }
}
