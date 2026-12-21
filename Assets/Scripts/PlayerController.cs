using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    private OutlineHelper OutlineHelper;
    public Camera _camera;
    public GameManager _gameManager;
    public MapController _mapController;
    public EnemyController _enemyController;
    public Material material;
    private Ray ray;
    public GameObject currGameobject;
    public GameObject prevGameobject;
    public List<GameObject> TowerPrefabs;
    public GameObject towerEmpty;
    public GameObject mapEmpty;
    private Vector2 lastPosition;
    private bool InteractionBlock = false;
    private bool focusLock = false;
    //private bool overUI = false;
    public event System.Action EscPress;
    public event System.Action<string, GameObject> OnTileFocused;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OutlineHelper = new OutlineHelper();
        InteractionBlock = false;
        focusLock = false;
    }

    public void OnEnable()
    {
        _gameManager.OnGameOver += GameOver;
    }

    public void OnDisable()
    {
        _gameManager.OnGameOver -= GameOver;
    }
    public void MouseMove(InputAction.CallbackContext context)
    {
        Vector2 ContextValue = context.ReadValue<Vector2>();

        //overUI = EventSystem.current.IsPointerOverGameObject();

        if (Vector2.Distance(lastPosition, ContextValue) < 50f || InteractionBlock)
        {
            return;
        }

        lastPosition = ContextValue;
        
        if (focusLock)
        {
            return;
        }

        TileFinder(lastPosition);        
    }

    private void TileFinder(Vector2 mousePosition, bool allowRepeat = false)
    {
        if (_camera != null)
        {
            ray = _camera.ScreenPointToRay(mousePosition);
        }       

        RaycastHit hit;
                
        if (Physics.Raycast(ray, out hit, 100, OutlineHelper.layerMask))
        {
            if (hit.collider.gameObject.CompareTag("Placeable") || hit.collider.gameObject.CompareTag("Tower"))
            {
                if (hit.collider.gameObject != currGameobject || allowRepeat)
                {
                    currGameobject = hit.collider.gameObject;

                    OutlineHelper.SetIndex(currGameobject, true);


                    if (prevGameobject != null && !allowRepeat)
                    {
                        OutlineHelper.SetIndex(prevGameobject, false);
                    }

                    prevGameobject = currGameobject;
                }

            }
            else
            {
                if (prevGameobject != null)
                {
                    OutlineHelper.SetIndex(prevGameobject, false);
                    currGameobject = null;
                    prevGameobject = null;
                }
            }

        }
        else
        {
            if (prevGameobject != null)
            {
                OutlineHelper.SetIndex(prevGameobject, false);
                currGameobject = null;
                prevGameobject = null;
            }
        }
    }
    public void MouseClick(InputAction.CallbackContext context)
    {       
        if (InteractionBlock || EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (context.phase != InputActionPhase.Performed)
            return;

        if (focusLock)
        {
            FocusController(false);
            EscPress?.Invoke();
            //return;
        }

        if (currGameobject != null)
        {
            if (context.ReadValueAsButton())
            {
                if (currGameobject.CompareTag("Placeable") || currGameobject.CompareTag("Tower"))
                {
                    FocusController(true);
                    OnTileFocused?.Invoke(currGameobject.tag,currGameobject);
                }            
            }
        }
    }

    public void AltHold(InputAction.CallbackContext context)
    {
        if (Time.timeScale < 1f)
        {
            return;
        }

        var Ranges = GameObject.FindGameObjectsWithTag("Range");

        if (Ranges.Length == 0)
        {  return; }

        

        switch (context.phase)
        {
            case InputActionPhase.Performed:
                if (currGameobject != null)
                    OutlineHelper.SetIndex(currGameobject, false);

                foreach (var item in Ranges)
                {
                    OutlineHelper.SetIndex(item, true);
                }
                OutlineHelper.OutlineBlock = true;
                break;
            case InputActionPhase.Canceled:
                OutlineHelper.OutlineBlock = false;
                foreach (var item in Ranges)
                {
                    OutlineHelper.SetIndex(item, false);
                }
                TileFinder(Mouse.current.position.ReadValue(),true);
                break;
            default:
                break;
        }

        
    }
    public void SpaceBarHold(InputAction.CallbackContext context)
    {
        if (Time.timeScale < 1f)
        { 
            return; 
        }

        switch (context.phase)
        {
            case InputActionPhase.Performed:
                Time.timeScale = 3f;
                break;
            case InputActionPhase.Canceled:
                Time.timeScale = 1f;
                break;
            default:
                break;
        }

    }
    public void PlaceTower()
    {
        var tempBuffer = Instantiate(TowerPrefabs[0], currGameobject.transform.position, Quaternion.identity);
        
        tempBuffer.transform.SetParent(towerEmpty.transform, true);
        
        tempBuffer.GetComponentInChildren<TowerDetection>().Init(_enemyController);
        
        currGameobject.transform.SetParent(tempBuffer.transform, true);
        
        OutlineHelper.SetIndex(currGameobject, false);
        
        currGameobject.tag = "Tower";
        
        OutlineHelper.SetIndex(currGameobject, true);
        
        prevGameobject = currGameobject;
        
        _gameManager.RemoveGold(10);

        FocusController(false);
    }

    public void DeleteTower()
    {
        var tempTower = currGameobject.transform.parent.gameObject;

        currGameobject.transform.SetParent(towerEmpty.transform, true);        
        
        currGameobject.tag = "Placeable";

        Destroy(tempTower);
    }
    public void RightMouseClick(InputAction.CallbackContext context)
    {
        //Rotating is not used right now but keeping it for potential use later
        if (context.phase != InputActionPhase.Performed)
            return;

        if (focusLock)
        {
            FocusController(false);
            EscPress?.Invoke();
            return;
        }
        //if (currGameobject != null)
        //{
        //    if (context.ReadValueAsButton() && currGameobject.CompareTag("Tower"))
        //    {
        //        currGameobject.transform.parent.Rotate(Vector3.up * 90);
        //    }
        //}
    }

    private void GameOver()
    {
        InteractionController(true);
    }

    public void InteractionController(bool interactionBlock)
    {
        this.InteractionBlock = interactionBlock;
    }

    public void FocusController(bool focusLock)
    {
        this.focusLock = focusLock;

        if (!focusLock && !InteractionBlock)
        {
            TileFinder(Mouse.current.position.ReadValue());
        }
    }
    public void EscapePress(InputAction.CallbackContext context)
    {
        if (context.ReadValueAsButton())
        {
            EscPress?.Invoke();
        }
    }
}
