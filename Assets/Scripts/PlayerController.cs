using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public float horizontalInput;
    public float speed = 10.0f;
    public float xRange = 10.0f;
    public GameObject projectilePrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        transform.Translate(Vector3.right * horizontalInput * Time.deltaTime * speed);
        /*if (transform.position.x < -21) //if the condition happens then: tala k vanexa tei hunxa.
        {
            transform.position = new Vector3(-21, transform.position.y, transform.position.z);/* hamlai player lai -21 unit vanda uta patti lana xaina.
                                                                                               so hamle x axis lai -21 nai rakhem ra,
                                                                                               aru ko position j xa tei rakhem.*/

        if (transform.position.x < -xRange) /* yeha Xrange vanni euta variable use garera code lai clean gareko ho.
                                             * xRange variable use garera yeha duitai -ve x axis or +ve x axis bata,
                                             * player lai uta patti jana bata rokxa.*/
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }
        if (Input.GetKeyDown(KeyCode.Space)) /* yedi space key down vayo vane or press garyo vane.
                                              * KeyCode method vitra chai space xa hai.*/ 
        {
            //Lunch a projectile from the player.
            Instantiate(projectilePrefab, transform.position, projectilePrefab.transform.rotation);
            /*1. Instantiate(...).
             This is a built-in Unity function. Think of it as a "Copy/Paste" command or a 3D printer.
            It takes an existing object (a blueprint) and creates a physical clone of it in the game scene.
            
            2. The First Parameter: projectilePrefab.
            The "What": This is the object you want to copy.
            In Unity, a "Prefab" is a template. This variable likely holds a reference to a bullet, a rocket, or an arrow that you set up in your project folders.
            
            3. The Second Parameter: transform.position.
            The "Where": This tells Unity where to spawn the new object.
            transform.position refers to the position of the object running this script.
            Example: If this script is attached to a Player or a Gun, the bullet will spawn exactly where the Player or Gun is located.
            
            4. The Third Parameter: projectilePrefab.transform.rotation.
            The "Rotation": This tells Unity how to rotate the new object.
            Important Detail: This specific code is using the rotation of the Prefab itself, not the player.
            This means if your "Bullet Prefab" is saved facing North, the bullet will spawn facing North, regardless of which way the Player is looking. */
        }
    }
}
