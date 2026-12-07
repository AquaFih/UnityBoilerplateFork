using System;
using TMPro;
using UnityEngine;

public class Collectible : MonoBehaviour
{
    public NPCQuests NPC;
    public int collectibleCount;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            collectibleCount++;
            print(collectibleCount);
            Destroy(gameObject);
            

            //Destroy collectible once collected
            if (collectibleCount == 1)
            {
                NPC.quest1Complete = true;
                NPC.dashUnlocked = true;
            }
            else if (collectibleCount == 5)
            {
                NPC.quest2Complete = true;
            }
        }
    }
}
