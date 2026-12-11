using System.Collections.Generic;
using UnityEngine;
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
    private Vector2 lastPosition;
    private bool InteractionBlock = false;
    public event System.Action EscPress;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        OutlineHelper = new OutlineHelper();
        InteractionBlock = false;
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

        if (Vector2.Distance(lastPosition, ContextValue) < 50f || InteractionBlock)
        {
            return;
        }

        lastPosition = ContextValue;

        if (_camera != null)
        {
            ray = _camera.ScreenPointToRay(ContextValue);
        }

        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, 100, OutlineHelper.layerMask))
        {
            if (hit.collider.gameObject.CompareTag("Placeable") || hit.collider.gameObject.CompareTag("Tower"))
            {
                if (hit.collider.gameObject != currGameobject)
                {
                    currGameobject = hit.collider.gameObject;

                    OutlineHelper.SetIndex(currGameobject, true);


                    if (prevGameobject != null)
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
        if (InteractionBlock)
        {
            return;
        }

        if (currGameobject != null && _gameManager.Gold >= 10)
        {
            if (context.ReadValueAsButton() && currGameobject.CompareTag("Placeable"))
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

            }
        }
    }

    public void RightMouseClick(InputAction.CallbackContext context)
    {
        if (InteractionBlock)
        {
            return;
        }
        if (currGameobject != null)
        {
            if (context.ReadValueAsButton() && currGameobject.CompareTag("Tower"))
            {
                currGameobject.transform.parent.Rotate(Vector3.up * 90);
            }
        }
    }

    private void GameOver()
    {
        InteractionController(false);
    }

    public void InteractionController(bool interactionBlock)
    {
        this.InteractionBlock = interactionBlock;
    }
    public void EscapePress(InputAction.CallbackContext context)
    {
        if (context.ReadValueAsButton())
        {
            EscPress?.Invoke();
        }
    }
}
