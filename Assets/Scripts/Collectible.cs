using UnityEngine;

public class Collectible : MonoBehaviour
{
    public NPCQuests NPC;
    public static int collectibleCount;

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            collectibleCount++;
            print("Stars collected: " + collectibleCount);
            Vector3 currentPos = transform.position;
            transform.position = new Vector3(currentPos.x, -50f, currentPos.z);

            if (collectibleCount == 1)
            {
                NPC.quest1Complete = true;
            }
            else if (collectibleCount == 5)
            {
                NPC.quest2Complete = true;
            }
        }
    }
}
