using Fusion;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;

public class LocalPlayerController : NetworkBehaviour
{   

    [Header("Prefabs & Assets")]
    [SerializeField] private BallController _prefabBall;


    [Header("Vars")]
    [Networked] private TickTimer spawnInterval {get; set;}
    private Vector3 _forward = Vector3.forward;
    private NetworkCharacterController _cc; //The Fusion component to control an entity




    private void Awake() {
        _cc = GetComponent<NetworkCharacterController>();
        _forward = transform.forward;
    }



    /// <summary>
    /// This method gets called on every simulation tick. Inputs received over the network should be applied
    /// under FixedUpdateNetwork to make sure the correct input is applied each tick.
    /// </summary>
    public override void FixedUpdateNetwork()
    {
        // //Returns true if the OnInput method received a valid Input of type NetworkInputData
        // if(GetInput(out NetworkInputData data)) //Basically fetch the input from the network
        // {
        //     data.direction.Normalize();
        //     _cc.Move(5*data.direction*Runner.DeltaTime);

        //     if(data.direction.sqrMagnitude > 0)
        //     {
        //         _forward = data.direction; //Store the forward direction if it's greater than 0 (any direction)
        //     }

        //     //HasStateAuthority checks if this piece of code is running on the host PC. Meaning only when the message gets to the host
        //     //will it be created, and then synced to the other players.
        //     if (HasStateAuthority && spawnInterval.ExpiredOrNotRunning(Runner))
        //     {
                
        //         //Check for mouse press
        //         if(data.buttons.IsSet(NetworkInputData.MOUSEBUTTON1))
        //         {
        //             //Set the delay
        //             spawnInterval = TickTimer.CreateFromSeconds(Runner,0.5f);

        //             //Instatiate a ball in front of the player, with the same direction as the forward of the player. Give 
        //             //This network object input authority over the ball (why?)
        //             Runner.Spawn(_prefabBall,
        //             transform.position + _forward, Quaternion.LookRotation(_forward),
        //             Object.InputAuthority, (runner, o) =>
        //             {
        //                 //Initialize the ball before syncing it, ensuring the TickTimer is properly 
        //                 o.GetComponent<BallController>().Init();
        //             }); 
        //         }
        //     }

        // }
    }

    
}
