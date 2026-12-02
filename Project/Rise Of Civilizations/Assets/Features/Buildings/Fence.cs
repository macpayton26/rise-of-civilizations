using UnityEngine;

public class Fence : MonoBehaviour
{
    // fence will have two types, wood fence/rock fence
    // each fence will have a price, 10 of each type
    // each fence object will have an owner id

    //const int COST = 10; // place in player dictionary , have refund be 5 
    private int fenceID;
    private int health = 5;
    private int ownerID;
    private GridNode currentGridNode;
    public enum FenceTypeEnum{
        Wood,
        Stone
    }
    public FenceTypeEnum fenceType;
    
    // constructor
    public Fence(int fenceID,int type, Player player){
        this.ownerID = player.getplayerID();
        this.fenceID = fenceID;
        //this.currentGridNode = FencePlacement(player.weakestunit());

    }

    // empty constructor
    public Fence(){
        this.ownerID = -1;
        this.fenceID = -1;
        //this.fenceType = FenceTypeEnum.Wood;
    }

    // helper function for gridnode placement in initialization
    public GridNode FencePlacement(GridNode unitNode){
        // start by check the right neighbor frst
        // then check up
        // check left
        // check down
        // if none return null
        return null;
    }

    
    // catch error : every fence constructor call should have a type and a valid player ID

    public bool spawnfence(){
        // call in generateGridNode to get a node to place the fence
        GridNode fence_placement = null;
        // call in the fence manager to upload the prefab 
        // at this location of the fence using this.type

        return true;
    }

    
}
