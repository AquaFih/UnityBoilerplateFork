using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;


public class NPCQuests : MonoBehaviour
{
    private bool playerInRange;
    private bool displayingText;
    public bool quest1Complete = false;
    public bool quest2Complete = false;

    public GameObject questTextObject;
    public TextMeshProUGUI questText;
    public GameObject collectible;
    public PlayerMovement Player;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E) && (((Player.canInteract) && (playerInRange)) || displayingText))
        {
            if (displayingText)
            {

                questTextObject.SetActive(true);
                displayingText = true;
            }
            else
            {
                if (quest2Complete)
                {
                    questTextObject.SetActive(true);
                    displayingText = true;
                    questText.text = "Oh wow you actually found them all...";
                    StartCoroutine(ChangeTextRoutine());
                }
                else if (quest1Complete)
                {
                    questTextObject.SetActive(true);
                    displayingText = true;
                    questText.text = "You collected my wonderful star!";
                    StartCoroutine(ChangeTextRoutine());
                }
                else 
                {
                    questTextObject.SetActive(true);
                    displayingText = true;
                    collectible.SetActive(true);
                    questText.text = "Hi I'm John."; // first text
                    StartCoroutine(ChangeTextRoutine()); // finishes the text in coroutine
                }
            }
            
        }
    }

    // NPC LINES
    IEnumerator ChangeTextRoutine()
    {
        if (quest2Complete) // 1 star found
        { 
            yield return new WaitForSeconds(3f);
            questText.text = "Thanks so much for the help!!";
            yield return new WaitForSeconds(3f);
            questText.text = "You just like completed the game and stuff..";
            yield return new WaitForSeconds(3f);
            questText.text = "Congrats!!";
            yield return new WaitForSeconds(2f);
            questText.text = "";
            yield return new WaitForSeconds(2f);
            SceneManager.LoadScene("Win");
        }
        else if (quest1Complete) // All 5 stars found
        {
            yield return new WaitForSeconds(3f);
            questText.text = "Yeah so you can hold LMB to activate wavedash";
            yield return new WaitForSeconds(3f);
            questText.text = "And then rotate in the direction you wanna dash before releasing";
            yield return new WaitForSeconds(4f);
            questText.text = "Okay now go find four more of my stars and bring them back please.";
            yield return new WaitForSeconds(4f);
            questText.text = "";
        }
        else // Quest 1 or 2 not yet complete - No stars found
        {
            yield return new WaitForSeconds(1.5f);
            questText.text = "Go find one of my stars around the map and I'll show you a cool trick!";
            yield return new WaitForSeconds(3f);
            questText.text = "";
        }
        
    }

    // COLLISIONS WITH NPC
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Player.canInteract = true;
            playerInRange = true;
            print("In range");
        }
    }
    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            Player.canInteract = false;
            playerInRange = false;
            print("Out of range");

            // Hides text when player goes out of range
            questTextObject.SetActive(false);
            displayingText = false;
        }
    }
}
