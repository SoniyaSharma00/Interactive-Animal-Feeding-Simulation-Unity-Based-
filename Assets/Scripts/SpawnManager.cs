using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public GameObject[] animalPrefabs;
    /* yo array banako ho hai.
     hamle random animal random thaau ma random time ma aaos vanna ko lagi yo chahinxa paxi code ma.
     [fox.moose,doe] yesari array ma arrange garxam hamle.[0,1,2] index ma.
     array ko size chai unity ko inspector bata change garna milxa(assign pani garnu parxa). array variable use garepaxi*/

    private float spawnRangeX = 20;
    private float spawnPosZ = 20;
    private float startDelay = 2;
    private float spawnInterval = 1.5f;
    void Start()
    {
        InvokeRepeating("SpawnRandomAnimal", startDelay, spawnInterval);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.S))
        {

            //int animalIndex = Random.Range(0, animalPrefabs.Length);
            /*animalIndex: This is the name we are giving this container. We will use this name later to tell Unity which animal we selected.
             
              2. Random.Range( ... , ... )
              This is a standard Unity command. It works like rolling a die or spinning a wheel.
              It asks for two numbers: a Minimum (start) and a Maximum (end).

            3. The Minimum: 0
            Why 0? In programming (C#), lists and arrays always start counting at 0, not 1.
            The 1st item is at Index 0.
            The 2nd item is at Index 1.
            So, we tell the randomizer to start looking from the very first slot.

            4. The Maximum: animalPrefabs.Length
            animalPrefabs: This is your list/array of animals.
            Length: This automatically counts how many items are in that list.
            If you dragged 3 animals (Cow, Dog, Horse) into the Inspector, .Length equals 3.
            Why is this smart?
            If you decide later to add a Chicken and a Pig to your game, the .Length automatically updates to 5.
            You never have to rewrite this line of code. It adapts to whatever is in the list.*/

            //Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, spawnPosZ); //code clear garna lai

             //Instantiate(animalPrefabs[animalIndex], spawnPos ,animalPrefabs[animalIndex].transform.rotation);//code clear garepaxi baneko ho hai yo chai.

            /*1. The Trigger: Input.GetKeyDown(KeyCode.S).
              This is the "listening" part of the code.
              Input: This accesses your keyboard/mouse.
              GetKeyDown: This is very specific. It means the code runs only once the moment your finger touches the key. If you hold the 'S' key down, it won't keep spawning animals; you have to lift your finger and press again.
              KeyCode.S: This specifies the 'S' key.
              
            2. The Object: animalPrefabs[animalIndex]
              In your previous code, you spawned a single variable (projectilePrefab). Here, you are doing something smarter:
              animalPrefabs: This is an Array (a list) of different animals (e.g., 0=Dog, 1=Cow, 2=Horse).
              [animalIndex]: This is a number variable defined elsewhere. It acts as a pointer.
              Meaning: "Go into the list of animals and pick the one sitting at slot number animalIndex."
              
            3. The Position: new Vector3(0, 0, 20)
              In your previous code, you spawned objects at transform.position (where the player was). Here, you are hard-coding a specific location.
              new Vector3: This creates a new coordinate point in space.
              (0, 0, 20):
              X = 0: Dead center (Left/Right).
              Y = 0: On the ground (Up/Down).
              Z = 20: 20 units ahead into the screen (Forward).
              Meaning: No matter where you are standing, the animal will always magically appear at this exact coordinate (0, 0, 20).
              
            4. The Rotation:animalPrefabs[animalIndex].transform.rotation
               The piece acts as the Rotation instruction for the new object.
               animalPrefabs[animalIndex].transform.rotation
               Here is the breakdown:
               animalPrefabs[animalIndex]
               As mentioned before, this grabs the specific blueprint you want to spawn (for example, a "Cow" from your list).
               transform.
               Every object in Unity has a "Transform" component. This component holds three things: Position, Rotation, and Scale. This part of the code says, "Look at the components attached to that Cow blueprint."
               rotation.
               This is the specific value we want. It says: "What direction is the Cow facing in the original file?"
            
            Summary:
              You are telling the game:
              "Wait for me to tap 'S'. When I do, look at my list of animals, pick the one I currently have selected, and drop it onto the map exactly 20 meters in front of the world center."*/



            SpawnRandomAnimal();// tala banako custom method lai yeha call gareko
        }



    }
    void SpawnRandomAnimal() // costum method banako.
    {
        int animalIndex = Random.Range(0, animalPrefabs.Length);
        Vector3 spawnPos = new Vector3(Random.Range(-spawnRangeX, spawnRangeX), 0, spawnPosZ);
        Instantiate(animalPrefabs[animalIndex], spawnPos, animalPrefabs[animalIndex].transform.rotation);
    }
}
