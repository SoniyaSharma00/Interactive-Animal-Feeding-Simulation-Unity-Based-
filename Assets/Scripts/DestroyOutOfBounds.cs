using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    private float topBound = 30.0f;
    private float lowerBound = -10f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(transform.position.z> topBound)
        {
            Destroy(gameObject);
        }
        else if (transform.position.z < lowerBound)
        {
            Debug.Log("Game Over!");
            Destroy(gameObject);
        }
        /* 1. The Concept: The Z-Axis (transform.position.z).
          In a 3D game engine like Unity, space is defined by X, Y, and Z coordinates.
          X: Left / Right
          Y: Up / Down
          Z: Forward / Backward (Depth)
          By writing transform.position.z, you are telling the computer: "I don't care how high up this object is (Y), and I don't care how far left or right it is (X). Only look at its depth (Forward/Backward position)."
          
        2. The Variables: Invisible Walls (topBound & lowerBound)
          Somewhere earlier in your script, you likely defined two numbers, for example:
          float topBound = 30;
          float lowerBound = -10;
          Think of these numbers as invisible lines drawn on the floor of your game world.
          topBound: The maximum distance "forward" an object can go.
          lowerBound: The maximum distance "backward" an object can go.

          3. The Logic Flow (If / Else If)
          The code functions as a gatekeeper checking the object's ID card every single frame (typically inside an Update() loop).
                Check 1: The Top Limit
                       if(transform.position.z > topBound)
                       Translation: "Is my current Z position (e.g., 35) bigger than the limit (e.g., 30)?"
                       Result: If yes, the object has gone "off-screen" at the top.
                       Action: Destroy(gameObject); (Delete it).
               Check 2: The Bottom Limit
                       else if (transform.position.z < lowerBound)
                       Translation: "Okay, I wasn't off the top... but acts as a secondary check. Is my current Z position (e.g., -15) smaller than the lower limit (e.g., -10)?"
                       Note: In math, -15 is smaller than -10.
                       Result: If yes, the object has gone "off-screen" at the bottom.
                       Action: Destroy(gameObject); (Delete it).
          
        4. The Action: Destroy(gameObject)
          This is a critical command for game performance.
          gameObject: This keyword refers to the entire object this script is attached to (the mesh, the collider, the sound effects, and the script itself).
          Destroy(): This removes the object from the computer's RAM (memory).*/
        
    }
}
