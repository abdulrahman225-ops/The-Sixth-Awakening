using System.Collections;  // lets the script use coroutines (IEnumerator)
using System.Collections.Generic;  // lets the script use lists and dictionaries
using UnityEngine;  // gives access to Unity's classes

// Lab 7: collectable items with different values (bronze 1, silver 5, gold 10).
// In this game they are memory fragments; Level 3's Memory Records are also counted for the vault door.
public class CoinPickup : MonoBehaviour  // the pickup script, attached to every collectable
{
    public int coinValue = 1;  // how many points this pickup is worth
    public bool isMemoryRecord = false;   //Level 3: one of the records needed to open the vault
    public AudioClip pickupSound;  // sound played when it is picked up
    public string pickupMessage = "";  // optional message shown when it is picked up
    public bool showTruthFlash = false;   //Level 5: a Truth Shard flashes the real throne room

    void OnTriggerEnter2D(Collider2D other)  // called when something enters the pickup's trigger collider
    {
        if (other.tag == "Player")  // only the player can collect it
        {
            other.GetComponent<PlayerStats>().CollectCoin(coinValue);  // add the value to the player's score
            if (AudioManager.instance != null)  // if the Audio Manager exists
            {
                AudioManager.instance.PlaySingle(pickupSound);  // play the pickup sound
            }
            if (isMemoryRecord)  // if this is one of Level 3's Memory Records
            {
                VaultDoor vault = FindObjectOfType<VaultDoor>();  // find the vault door in the scene
                if (vault != null)  // if there is a vault door
                {
                    vault.RecordFound();  // tell the vault one more record was found
                }
            }
            if (showTruthFlash)  // if this is a Level 5 Truth Shard
            {
                TruthFlash.Play();  // flash the real throne room for a moment
            }
            if (pickupMessage != "")  // if a message was set
            {
                MessageDisplay.Show("", pickupMessage, 2.5f);  // show it for 2.5 seconds
            }
            Destroy(this.gameObject); //the item disappears once picked up
        }
    }
}
