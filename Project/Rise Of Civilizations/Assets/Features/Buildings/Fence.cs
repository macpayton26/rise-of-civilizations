using UnityEngine;

public class Fence : MonoBehaviour
{
    // fence will have two types, wood fence/rock fence
    // each fence will have a price, 10 of each type
    // each fence object will have an owner id

    
    private GridNode gridnode;
    private int ownerID;
    private int health = 5;
    public enum FenceType{
        Wood,
        Stone
    }
    // constructor
    public Fence(int playerID, int type){
        this.ownerID = playerID;
        if (type == 1){
            // figure out how to set the type to wood
            //this.FenceType = Wood;
        }
    }
    
    // catch error : every fence constructor call should have a type and a valid player ID

    public GridNode generateGridNode(GridNode starterNode){
        GridNode gridnode = null;
        // not ramdom
            // the gridnode for the initial fence spawning will be
            // a free (nothing is on the node) but grass tile and nearest to the initial starter building
                
        return gridnode;
        
    }

    public bool spawnfence(){
        // call in generateGridNode to get a node to place the fence
        GridNode fence_placement = null;
        // call in the fence manager to upload the prefab 
        // at this location of the fence using this.type

        return true;
    }

    
}
