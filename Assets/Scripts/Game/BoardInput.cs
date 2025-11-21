using UnityEngine;
using UnityEngine.InputSystem;

namespace MiniIT.MERGE
{
    public class BoardInput : MonoBehaviour
    {
        [SerializeField]
        private Camera mainCamera = null;

        [SerializeField]
        private BoardController board = null;

        [SerializeField]
        private InputActionReference clickAction = null;

        [SerializeField]
        private float dragThreshold = 10.0f;

        private bool isPointerDown = false;
        private Vector2 pointerDownPosition;
        private MergeItem pressedItem = null;

        private void OnEnable()
        {
            if (clickAction != null && clickAction.action != null)
            {
                clickAction.action.started += OnClickStarted;
                clickAction.action.canceled += OnClickCanceled;
                clickAction.action.Enable();
            }
        }

        private void OnDisable()
        {
            if (clickAction != null && clickAction.action != null)
            {
                clickAction.action.started -= OnClickStarted;
                clickAction.action.canceled -= OnClickCanceled;
                clickAction.action.Disable();
            }
        }

        private void Update()
        {
            if (!isPointerDown)
            {
                return;
            }    

            if (pressedItem == null)
            {
                return;
            }

            Vector2 screenPosition;
            if (!TryGetPointerPosition(out screenPosition))
            {
                return;
            }

            Vector3 worldPoint;
            if (!TryGetWorldPoint(screenPosition, out worldPoint))
            {
                return;
            }

            pressedItem.SetDragWorldPosition(worldPoint);
        }

        private void OnClickStarted(InputAction.CallbackContext context)
        {
            if (mainCamera == null || board == null)
            {
                return;
            }

            Vector2 screenPosition;
            if (!TryGetPointerPosition(out screenPosition))
            {
                return;
            }

            isPointerDown = true;
            pointerDownPosition = screenPosition;

            pressedItem = RaycastItem(screenPosition);
        }

        private void OnClickCanceled(InputAction.CallbackContext context)
        {
            if (!isPointerDown)
            {
                return;
            }

            isPointerDown = false;

            Vector2 screenPosition;
            if (!TryGetPointerPosition(out screenPosition))
            {
                if (pressedItem != null)
                {
                    pressedItem.SnapToGridPosition();
                }

                pressedItem = null;
                return;
            }

            float distance = (screenPosition - pointerDownPosition).magnitude;
            MergeItem releaseItem = RaycastItem(screenPosition);

            Vector3 worldPoint;
            GridCell worldCell = null;

            if (TryGetWorldPoint(screenPosition, out worldPoint))
            {
                worldCell = board != null ? board.GetCellAtWorldPosition(worldPoint) : null;
            }

            if (distance <= dragThreshold)
            {
                MergeItem targetItem = releaseItem != null ? releaseItem : pressedItem;

                if (targetItem != null)
                {
                    board.HandleItemClick(targetItem);
                }
                else if (worldCell != null && worldCell.IsEmpty)
                {
                    board.HandleEmptyCellClick(worldCell);
                }
            }
            else
            {
                if (pressedItem != null && releaseItem != null)
                {
                    board.HandleItemDrag(pressedItem, releaseItem);
                }
                else if (pressedItem != null && releaseItem == null && worldCell != null && worldCell.IsEmpty)
                {
                    board.HandleItemMove(pressedItem, worldCell);
                }
            }

            if (pressedItem != null)
            {
                pressedItem.SnapToGridPosition();
            }

            pressedItem = null;
        }

        private MergeItem RaycastItem(Vector2 screenPosition)
        {
            if (mainCamera == null)
            {
                return null;
            }

            Ray ray = mainCamera.ScreenPointToRay(screenPosition);
            RaycastHit hit;

            if (!Physics.Raycast(ray, out hit))
            {
                return null;
            }

            MergeItem item = hit.collider.GetComponent<MergeItem>();
            return item;
        }

        private bool TryGetPointerPosition(out Vector2 position)
        {
            if (Pointer.current != null)
            {
                position = Pointer.current.position.ReadValue();
                return true;
            }

            position = Vector2.zero;
            return false;
        }

        private bool TryGetWorldPoint(Vector2 screenPosition, out Vector3 worldPoint)
        {
            worldPoint = Vector3.zero;

            if (mainCamera == null)
            {
                return false;
            }

            Ray ray = mainCamera.ScreenPointToRay(screenPosition);
            Plane plane = new Plane(Vector3.up, Vector3.zero);
            float distance;

            if (!plane.Raycast(ray, out distance))
            {
                return false;
            }

            worldPoint = ray.GetPoint(distance);
            return true;
        }
    }
}