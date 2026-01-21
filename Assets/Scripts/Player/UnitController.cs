///----------------------------------------------------------------------
/// UnitController.cs
/// This script will handle drawing a square box to select units on the map
/// ----------------------------------------------------------------------

using System.Collections.Generic;
using Fusion;
using UnityEngine;
using UnityEngine.InputSystem;
public class UnitController : NetworkBehaviour
{

    [SerializeField] private GameObject _selectionBoxVisualPrefab;
    private RectTransform selectionBoxVisual;
    [SerializeField] private List<ControllableUnit> selectedUnits = new List<ControllableUnit>();
    private Vector2 _boxStartPos;
    private bool _isSelecting = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void Spawned()
    {
        selectionBoxVisual = Instantiate(_selectionBoxVisualPrefab, GameObject.Find("Canvas").transform).GetComponent<RectTransform>();
        selectionBoxVisual.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (Object == null || !Object.HasInputAuthority)
        {
            Debug.LogWarning("No Input Authority on UnitController, skipping Update");
            return;
        }

        if(Mouse.current.leftButton.isPressed)
        {
            if(!_isSelecting)
            {
                OnMouseDown();
            }

            OnMouseDrag();
            
        }

        if(_isSelecting && !Mouse.current.leftButton.isPressed)
        {
            OnMouseUp();
        }

        if(Mouse.current.rightButton.wasPressedThisFrame)
        {
            Vector3 mousePosition = Mouse.current.position.ReadValue();
            Ray ray = Camera.main.ScreenPointToRay(mousePosition);
            if(Physics.Raycast(ray, out RaycastHit hitInfo))
            {
                //Issue move command to all selected units
                IssueMoveCommand(hitInfo.point);
            }
        }
    }

    #region - Box Drawing and Selection
    private void OnMouseDown()
    {
        Debug.Log("Mouse Down");
        //Start drawing the selection box
        selectionBoxVisual.gameObject.SetActive(true);

        //Record the start position
        _boxStartPos = Mouse.current.position.ReadValue();
        _isSelecting = true;

    }

    /// <summary>
    /// To accurately draw the selection box we need to calulate the point between the start pos (on click)
    /// and where the mouse is currently. This will provide a box no matter the direction the mouse is dragged
    /// </summary>
    private void OnMouseDrag()
    {
        Debug.Log("Mouse Drag");

        // ScreenPointToLocalPointInRectangle()

        Vector2 currentMousePos = Mouse.current.position.ReadValue(); //Current pos
        Vector2 boxCenter = (_boxStartPos + currentMousePos) / 2; //Compute the center point

        selectionBoxVisual.position = boxCenter; //Position it in the center

        //Box width is the difference between mouse positions on the X axis
        //Box height is the difference between mouse positions on the Y axis
        
        Vector2 boxSize = new Vector2(Mathf.Abs(_boxStartPos.x - currentMousePos.x), Mathf.Abs(_boxStartPos.y - currentMousePos.y));

        selectionBoxVisual.sizeDelta = boxSize;
    }

    private void OnMouseUp()
    {
        Debug.Log("Mouse Up");
        //Stop drawing the selection box
        selectionBoxVisual.gameObject.SetActive(false);
        _isSelecting = false;

        //Tell the old units they are no longer selected
        foreach(ControllableUnit unit in selectedUnits)
        {
            unit.SetSelectedVisual(false);
        }

        //Reset the list
        selectedUnits.Clear();

        //Select the units within the box
        SelectUnitsInBox(); 
    }

    private void SelectUnitsInBox()
    {
        //Save the corners of the selection box

        //Fetch the horizontal bounds
        float minX = Mathf.Min(_boxStartPos.x, Mouse.current.position.x.ReadValue());
        float maxX = Mathf.Max(_boxStartPos.x, Mouse.current.position.x.ReadValue());

        //Fetch the vertical bounds
        float minY = Mathf.Min(_boxStartPos.y, Mouse.current.position.y.ReadValue());
        float maxY = Mathf.Max(_boxStartPos.y, Mouse.current.position.y.ReadValue());

        Rect selectionRect = new Rect(minX,minY,maxX-minX,maxY-minY);

        //Find all selectable units in the scene
        List<ControllableUnit> allUnits = GameManager.Instance.GetAllUnits();

        foreach(ControllableUnit unit in allUnits)
        {
            if(unit == null) continue;

            if(unit.Object.HasInputAuthority) //If I spawned this unit (have input authority)
            {
                //Convert the unit's world position to screen position
                Vector3 unitScreenPos = Camera.main.WorldToScreenPoint(unit.transform.position);

                //Check if the unit's screen position is within the selection rectangle
                if(selectionRect.Contains(unitScreenPos, true))
                {
                    selectedUnits.Add(unit);
                    unit.SetSelectedVisual(true);
                }
            }
        }
    }

    #endregion

    #region - Unit Commands

    private void IssueMoveCommand(Vector3 targetPosition)
    {
        //First we need to convert the selected units to their network IDs. 
        //Starting to think it would be easier to just store these as NetworkObjects
        NetworkId[] unitNetworkIds = new NetworkId[selectedUnits.Count];
        for(int i = 0; i < selectedUnits.Count; i++)
        {
            unitNetworkIds[i] = selectedUnits[i].Object.Id;
        }

        //Call the RPC to issue the move command on the server
        RPC_IssueMoveCommandToServer(targetPosition, unitNetworkIds);   
    }

    //The source is whoever holds the input authority (the local player)
    //The target is the state authority (the server/host)
    //We set HostMode to SourceIsHostPlayer to allow the host to issue commands to itself
    [Rpc(RpcSources.InputAuthority,RpcTargets.StateAuthority, HostMode = RpcHostMode.SourceIsHostPlayer)]
    public void RPC_IssueMoveCommandToServer(Vector3 targetPosition, NetworkId[] unitNetworkIds)
    {
        foreach(NetworkId netId in unitNetworkIds) //For each unit
        {
            NetworkObject netObj = Runner.FindObject(netId); //Fetch the object from the Runner
            if(netObj != null)
            {
                ControllableUnit unit = netObj.GetComponent<ControllableUnit>(); //Fetch the component
                if(unit != null)
                {
                    unit.SetDestination(targetPosition); //Set its destination. This will be propagated through the network
                }
            }
        }
    }
    

    


    #endregion
}
