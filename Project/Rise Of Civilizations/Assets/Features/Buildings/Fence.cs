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
    private char visual_key;
    private bool isDefending;
    // private bool isActive; // lock 
    private GridNode currentGridNode;
    public enum FenceTypeEnum{
        Wood,
        Stone
    }
    public FenceTypeEnum fenceType;
    
    // constructor, each fence must have a type and player
    public Fence(int fenceID,int type, Player player){
        // check that a player and type are valid
        if((type != 0 || type != 1) && (player == null)){
            Debug.LogError("Invalid Fence Creation! Needs a fence type and a player object");
            return;
        }
        this.fenceID = fenceID;
        this.ownerID = player.getplayerID();
        if(type == 1){
            this.fenceType = Fence.FenceTypeEnum.Wood;
        } else {this.fenceType = Fence.FenceTypeEnum.Stone;}
        //this.currentGridNode = FencePlacement(player.weakestunit());
    }

    // helper function to check empty and walkable node
    public bool emptyNode(GridNode testNode){
        if ((testNode.getWalkable() == true) && (testNode.isOccupied == false) && 
            (testNode.isUnitPresent == false) && (testNode.isFencePresent == false)){
                return true;
            } else {return false;} 
    }


    // helper function for gridnode placement in initialization
    public (GridNode placementNode, char visualKey)? FencePlacement(GridNode unitNode){
        // send in the weakest unit of the player
        // check rightnode
        GridNode rightNode = new GridNode(unitNode.getX()+ 1, unitNode.getY(),Vector3.zero, TerrainType.Grass);
        GridNode leftNode = new GridNode(unitNode.getX() - 1, unitNode.getY(),Vector3.zero, TerrainType.Grass);
        GridNode upNode = new GridNode(unitNode.getX(), unitNode.getY() + 1,Vector3.zero, TerrainType.Grass);
        GridNode downNode = new GridNode(unitNode.getX(), unitNode.getY() -1,Vector3.zero, TerrainType.Grass);
        if(emptyNode(rightNode)){
            return (rightNode, 'H');
        } else if(emptyNode(upNode)){
            return (upNode, 'V');
        }else if(emptyNode(leftNode)){
            return (leftNode, 'H');
        } else if (emptyNode(downNode)){
            return (downNode, 'V');
        }
        else {return null;}
    }


    public bool spawnfence(Unit weakUnit){
        // check if the unit sent to spawn the fence is valid
        var placement = this.FencePlacement(weakUnit.getCurrentNode());
        if (!placement.HasValue){
            Debug.LogError("There is no empty gridnode near this unit");
            return false;
        }
        // extract values and store them into the fence class
        setCurrentNode(placement.Value.placementNode);
        setVisualKey(placement.Value.visualKey);
        setDefence(true);


        // call in the fence manager to spawn in visuals
        if (this.visual_key == 'V'){
        // call in fence manager method using spawningNode
            return true;
        } else if (this.visual_key == 'H'){
            // call in fence manager method using spawningNode
            return true;
        } else {
            Debug.LogError("Invalid Visual Key");
            return false;
        }
    }

  
    public int defense(int strength){
        return -1;
    }

    // getters and setters
    internal int getFenceID(){ return this.fenceID;}
    internal int getHealth(){return this.health;}
    internal int getOwnerID(){return this.ownerID;}
    internal GridNode getCurrentNode(){return this.currentGridNode;}
    internal FenceTypeEnum getFenceType(){return this.fenceType;}
    internal char getVisualKey(){return this.visual_key;}
    internal bool getDefence(){return this.isDefending;}

    internal void setFenceID(int fenceID){this.fenceID = fenceID;}
    internal void setHealth(int health){this.health = health;}
    internal void setOwnerID(int ownerID){this.ownerID = ownerID;}
    internal void setCurrentNode(GridNode currentNode){this.currentGridNode = currentNode;}
    internal void setFenceType(FenceTypeEnum fencetype){this.fenceType = fencetype;}
    internal void setVisualKey(char key){this.visual_key = key;}
    internal void setDefence(bool defending){this.isDefending = true;}

}
