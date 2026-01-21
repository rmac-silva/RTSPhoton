using System.Collections.Generic;
using Fusion;
using Unity.VisualScripting;
using UnityEngine;

public class ControllableUnit : NetworkBehaviour
{


    [Networked] public int PlayerColorIndex { get; set; }
    private NetworkCharacterController _cc; //The Fusion component to control an entity
    [Range(0.1f, 3f)]
    [SerializeField] private float moveSpeed = 5f;
    [Range(40f, 90f)]
    [SerializeField] private float rotationSpeed = 5f;
    [SerializeField] private GameObject _selectionVisual;


    [SerializeField] private MeshRenderer _renderer;
    [SerializeField] private Material[] _playerMaterials;

    //We store the destination for this unity as a networked variable, so all clients know where the unit is going
    [Networked] private Vector3 destination { get; set; }

    private void Awake()
    {
        _cc = GetComponent<NetworkCharacterController>();
        _selectionVisual.SetActive(false);

        

    }

    public override void Render()
    {
        SetMaterial();
    }

    public void SetMaterial()
    {
        Debug.Log("Setting material for player index: " + PlayerColorIndex);
        if (_playerMaterials.Length > 0)
        {
            int index = PlayerColorIndex - 1;
            _renderer.material = _playerMaterials[index];
        }
    }

    public override void Spawned()
    {
        //Upon creation the controllable units register themselves with the local game manager
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RegisterUnit(this);
            destination = transform.position; //Set initial destination to current position
        }

    }

    public override void Despawned(NetworkRunner runner, bool hasState)
    {
        if (GameManager.Instance != null)
        {
            GameManager.Instance.RemoveUnit(this);
        }
    }

    public override void FixedUpdateNetwork()
    {
        // Calculate the direction to the networked target
        Vector3 direction = (destination - transform.position);

        direction.y = 0; //Ignore vertical difference
        float sqrDistance = direction.sqrMagnitude;



        if (sqrDistance > 0.1f) //If far away enough
        {
            direction.Normalize();

            //Rotate towards the target direction
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Runner.DeltaTime * rotationSpeed);

            _cc.Move(direction * Runner.DeltaTime * moveSpeed);
        }
    }



    public virtual void SetDestination(Vector3 targetPosition)
    {
        destination = targetPosition;
    }

    public void SetSelectedVisual(bool isSelected)
    {
        _selectionVisual.SetActive(isSelected);
    }



}