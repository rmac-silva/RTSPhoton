using Fusion;
using UnityEngine;

public struct NetworkInputData : INetworkInput
{
    //Mouse vars
    public const byte MOUSEBUTTON1 = 1;
    public const byte MOUSEBUTTON2 = 2;
    public NetworkButtons buttons; //Helps track the input state of multiple networked buttons with optimal bandwidth usage

}
