using System;
using System.Collections.Generic;
using Fusion;
using Fusion.Sockets;
using UnityEngine.InputSystem;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Linq;

public class BasicSpawner : MonoBehaviour, INetworkRunnerCallbacks
{

    private NetworkRunner _networkRunner;
    [SerializeField] NetworkPrefabRef _playerControllerPrefab;
    

    

    [Header("Mouse Inputs")]
    private bool _mousebutton1;
    private bool _mousebutton2;

    

    async void StartGame(GameMode mode, String roomName = "TestRoom")
    {
        //Add the network runner component
        _networkRunner = this.gameObject.AddComponent<NetworkRunner>();
        //Tell it we're going to be passing user input
        _networkRunner.ProvideInput = true;

        //Create a scene manager, responsible for instatiating NetworkObjects that are placed directly in the scene (I assume these 
        //are objects that are synced over the network).
        Fusion.INetworkSceneManager _sceneManager = gameObject.AddComponent<NetworkSceneManagerDefault>(); //Responsible for loading and unloading scenes

        //We pass the active scene, but this is only relevant for the host, since the clients will be forced to load the host's scene
        var _sceneRef = SceneRef.FromIndex(SceneManager.GetActiveScene().buildIndex); //Create the scene network asset from the current scene
        var sceneInfo = new NetworkSceneInfo();

        if(_sceneRef.IsValid)
        {
            sceneInfo.AddSceneRef(_sceneRef,LoadSceneMode.Additive); //Additive, adds to the existing scenes. Single removes other scenes
        }

        //Start or join (depending on gamemode) a session with a specific name
        var args = new StartGameArgs()
        {
            GameMode = mode,
            SessionName = roomName,
            Scene = _sceneRef,
            SceneManager = _sceneManager
        };

        await _networkRunner.StartGame( args );
    }

    private void OnGUI()
    {
    if (_networkRunner == null)
    {
        if (GUI.Button(new Rect(0,0,200,40), "Host")) //TODO - Replace with proper UI
        {
            StartGame(GameMode.Host);
        }
        if (GUI.Button(new Rect(0,40,200,40), "Join"))
        {
            StartGame(GameMode.Client);
        }
    }
    }

    public void OnConnectedToServer(NetworkRunner runner)
    {
        throw new NotImplementedException();
    }

    public void OnConnectFailed(NetworkRunner runner, NetAddress remoteAddress, NetConnectFailedReason reason)
    {
        throw new NotImplementedException();
    }

    public void OnConnectRequest(NetworkRunner runner, NetworkRunnerCallbackArgs.ConnectRequest request, byte[] token)
    {
        throw new NotImplementedException();
    }

    public void OnCustomAuthenticationResponse(NetworkRunner runner, Dictionary<string, object> data)
    {
        throw new NotImplementedException();
    }

    public void OnDisconnectedFromServer(NetworkRunner runner, NetDisconnectReason reason)
    {
        throw new NotImplementedException();
    }

    public void OnHostMigration(NetworkRunner runner, HostMigrationToken hostMigrationToken)
    {
        throw new NotImplementedException();
    }

    public void OnInput(NetworkRunner runner, NetworkInput input)
    {
        var localInputData = new NetworkInputData();

        

        localInputData.buttons.Set(NetworkInputData.MOUSEBUTTON1,_mousebutton1);
        localInputData.buttons.Set(NetworkInputData.MOUSEBUTTON2,_mousebutton2);

        _mousebutton1 = false;
        _mousebutton2 = false;

        //Set our gathered input to the NetworkInput
        input.Set(localInputData);
        
    }

    public void OnInputMissing(NetworkRunner runner, PlayerRef player, NetworkInput input)
    {
        throw new NotImplementedException();
    }

    public void OnObjectEnterAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
    {
        throw new NotImplementedException();
    }

    public void OnObjectExitAOI(NetworkRunner runner, NetworkObject obj, PlayerRef player)
    {
        throw new NotImplementedException();
    }

    public void OnPlayerJoined(NetworkRunner runner, PlayerRef player)
    {
        // If I'm the server, which wouldn't this always be true? I assume the OnPlayerJoined method will 
        // No, this method is called on all clients when a new player joins. Only the server should spawn the units
        
        if(_networkRunner.IsServer)
        {
            //Spawn a player controller for the joining player
            NetworkObject playerController = _networkRunner.Spawn(_playerControllerPrefab, Vector3.zero, Quaternion.identity, player);
            GameManager.Instance.InitializeNewPlayerUnits(player, runner, runner.ActivePlayers.Count());
        }
    }

    /// <summary>
    /// Remove the associated player's characters
    /// </summary>
    /// <param name="runner"></param>
    /// <param name="player"></param>
    public void OnPlayerLeft(NetworkRunner runner, PlayerRef player)
    {
        //Tell the player's controllable units to despawn, ideally
    }

    public void OnReliableDataProgress(NetworkRunner runner, PlayerRef player, ReliableKey key, float progress)
    {
        throw new NotImplementedException();
    }

    public void OnReliableDataReceived(NetworkRunner runner, PlayerRef player, ReliableKey key, ArraySegment<byte> data)
    {
        throw new NotImplementedException();
    }

    public void OnSceneLoadDone(NetworkRunner runner)
    {
        // throw new NotImplementedException();
    }

    public void OnSceneLoadStart(NetworkRunner runner)
    {
        // throw new NotImplementedException();
    }

    public void OnSessionListUpdated(NetworkRunner runner, List<SessionInfo> sessionList)
    {
        // throw new NotImplementedException();
    }

    public void OnShutdown(NetworkRunner runner, ShutdownReason shutdownReason)
    {
        //  throw new NotImplementedException();
    }

    public void OnUserSimulationMessage(NetworkRunner runner, SimulationMessagePtr message)
    {
        throw new NotImplementedException();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        _mousebutton1 = _mousebutton1 | Mouse.current.leftButton.isPressed;
        _mousebutton2 = _mousebutton2 | Mouse.current.rightButton.isPressed;
    }
}
