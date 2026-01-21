using System.Collections.Generic;
using Fusion;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Prefabs")]
    [SerializeField] private NetworkPrefabRef _controllableUnitPrefab;

    [Header("Refs")]
    [SerializeField] private List<GameObject> _spawnPoints;

    private List<ControllableUnit> _controllableUnits { get; set; }

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        } else
        {
            Instance = this;
        }
    }

    private void Start() {
        _controllableUnits = new List<ControllableUnit>();
    }

    public void RemoveUnit(ControllableUnit unit)
    {
        _controllableUnits.Remove(unit);
    }

    public void RegisterUnit(ControllableUnit unit)
    {
        _controllableUnits.Add(unit);
    }

    public List<ControllableUnit> GetAllUnits()
    {
        return _controllableUnits;
    }

    public void InitializeNewPlayerUnits(PlayerRef player, NetworkRunner runner, int playerNum)
    {
        for(int i = 0; i < 5; i++)
        {
            //Spawns five controllable units for this player. Tells the network 
            //that 5 new units are being created for this player
            GameObject unit = runner.Spawn(_controllableUnitPrefab, GetSpawnPoint(playerNum) + GetOffsetForUnitIndex(i), Quaternion.identity, player).gameObject;
            ControllableUnit controllableUnit = unit.GetComponent<ControllableUnit>();
            if (controllableUnit != null)
            {
                controllableUnit.PlayerColorIndex = playerNum;
            }

            
        }
    }

    private Vector3 GetSpawnPoint(int playerNum)
    {
        if(_spawnPoints.Count == 0) return Vector3.zero;

        int index = playerNum % _spawnPoints.Count;
        return _spawnPoints[index].transform.position;
    }

    private Vector3 GetOffsetForUnitIndex(int index)
    {
        float offsetAmount = 2f; //Distance between units
        int row = index / 5; //5 units per row
        int col = index % 5;

        return new Vector3(col * offsetAmount, 0, row * offsetAmount);
    }
}