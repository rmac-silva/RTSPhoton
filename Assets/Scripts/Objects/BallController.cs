using Fusion;
using UnityEngine;

public class BallController : NetworkBehaviour
{

    [Networked] private TickTimer life {get ; set ;} //Networked variables need to be properties, and have to have the get and set props

    public override void FixedUpdateNetwork()
    {
        if(life.Expired(Runner))
        {
            Runner.Despawn(Object); //Runner.Despawn despawns a gameobject with an associated Network Object associated.
            return;
        }

        transform.position += 5 * transform.forward * Runner.DeltaTime; //This is only synced up to the network
        // because we added a NetworkTransform script to our ball gameobject. Without it, the information would not be passed
    }

    // public override void Spawned()
    // {
             //This method is called after the local instance (on the local pc) has been created
             //If we were to initialize the timer here, it would mean the connecting player's ball would 
             //Disappear later than the host
    //     life = TickTimer.CreateFromSeconds(Runner, 5.0f);
    // }


    public void Init()
    {
        //Instead we create an init method that can be called from the player
        life = TickTimer.CreateFromSeconds(Runner, 5.0f);
    }


}
