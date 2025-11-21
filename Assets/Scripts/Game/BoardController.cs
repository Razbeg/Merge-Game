using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace MiniIT.MERGE
{
    public class BoardController : MonoBehaviour
    {
        [Header("Grid")]
        [SerializeField]
        private int width = 5;

        [SerializeField]
        private int height = 5;

        [SerializeField]
        private GridCell cellPrefab = null;

        [SerializeField]
        private MergeItem itemPrefab = null;

        [Header("Logic")]
        [SerializeField]
        private MergeItemSettings[] itemSettingsVariants = null;

        [SerializeField]
        private float spawnInterval = 2.0f;

        private Grid<GridCell> cells = null;
        private int score = 0;
        private bool isGameOver = false;
        private GridCell selectedCell = null;
        private Coroutine spawnLoopCoroutine = null;

        private void Awake()
        {
            Application.targetFrameRate = 60;
            CreateGrid();
        }

        private void Start()
        {
            spawnLoopCoroutine = StartCoroutine(SpawnLoop());
        }

        private void CreateGrid()
        {
            cells = new Grid<GridCell>(width, height);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    GridPosition position = new GridPosition(x, y);
                    GridCell cell = Instantiate(cellPrefab, transform);
                    cell.Init(position);

                    cells[x, y] = cell;
                }
            }
        }

        private IEnumerator SpawnLoop()
        {
            while (!isGameOver)
            {
                float timer = 0.0f;

                while (timer < spawnInterval && !isGameOver)
                {
                    timer += Time.deltaTime;

                    yield return null;
                }

                if (isGameOver)
                {
                    yield break;
                }

                TrySpawnNewItem();
            }
        }

        private void TrySpawnNewItem()
        {
            List<GridCell> emptyCells = new List<GridCell>();

            foreach (GridCell cell in cells)
            {
                if (cell != null && cell.IsEmpty)
                {
                    emptyCells.Add(cell);
                }
            }

            if (emptyCells.Count == 0)
            {
                return;
            }

            int index = Random.Range(0, emptyCells.Count);
            GridCell randomCell = emptyCells[index];

            MergeItemSettings settings = GetRandomItemSettings();
            SpawnItemInCell(randomCell, 1, settings);
        }

        private MergeItemSettings GetRandomItemSettings()
        {
            if (itemSettingsVariants == null || itemSettingsVariants.Length == 0)
            {
                return null;
            }

            int index = Random.Range(0, itemSettingsVariants.Length);
            return itemSettingsVariants[index];
        }

        private void SpawnItemInCell(GridCell cell, int level, MergeItemSettings settings)
        {
            MergeItem item = Instantiate(itemPrefab, cell.transform.position, Quaternion.identity, transform);
            item.Init(cell.Position, level, settings);

            cell.SetItem(item);
        }

        public void HandleItemClick(MergeItem item)
        {
            if (isGameOver)
            {
                return;
            }

            if (item == null)
            {
                selectedCell = null;
                return;
            }

            GridCell cell = FindCellByItem(item);
            if (cell == null)
            {
                return;
            }

            if (selectedCell == null)
            {
                SelectCell(cell);
            }
            else if (selectedCell == cell)
            {
                SelectCell(null);
            }
            else
            {
                TryMergeOrSwap(selectedCell, cell);
                SelectCell(null);
            }
        }

        public void HandleItemDrag(MergeItem fromItem, MergeItem toItem)
        {
            if (isGameOver)
            {
                return;
            }

            if (fromItem == null || toItem == null || fromItem == toItem)
            {
                return;
            }

            GridCell fromCell = FindCellByItem(fromItem);
            GridCell toCell = FindCellByItem(toItem);

            if (fromCell == null || toCell == null)
            {
                return;
            }

            TryMergeOrSwap(fromCell, toCell);
        }

        public void HandleEmptyCellClick(GridCell cell)
        {
            if (isGameOver)
            {
                return;
            }

            if (cell == null || !cell.IsEmpty)
            {
                return;
            }

            if (selectedCell == null || selectedCell.IsEmpty)
            {
                return;
            }

            MoveItem(selectedCell, cell);
            SelectCell(null);
        }

        public void HandleItemMove(MergeItem item, GridCell targetCell)
        {
            if (isGameOver)
            {
                return;
            }

            if (item == null || targetCell == null || !targetCell.IsEmpty)
            {
                return;
            }

            GridCell fromCell = FindCellByItem(item);
            if (fromCell == null || fromCell == targetCell)
            {
                return;
            }

            MoveItem(fromCell, targetCell);
            SelectCell(null);
        }

        public GridCell GetCellAtWorldPosition(Vector3 worldPosition)
        {
            int x = Mathf.RoundToInt(worldPosition.x);
            int y = Mathf.RoundToInt(worldPosition.z);

            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                return null;
            }

            return cells[x, y];
        }

        private GridCell FindCellByItem(MergeItem item)
        {
            foreach (GridCell cell in cells)
            {
                if (cell != null && cell.CurrentItem == item)
                {
                    return cell;
                }
            }

            return null;
        }

        private void SelectCell(GridCell cell)
        {
            if (selectedCell != null)
            {
                selectedCell.Highlight(false);
            }

            selectedCell = cell;

            if (selectedCell != null)
            {
                selectedCell.Highlight(true);
            }
        }

        private void MoveItem(GridCell fromCell, GridCell toCell)
        {
            if (fromCell == null || toCell == null)
            {
                return;
            }

            MergeItem item = fromCell.CurrentItem;
            if (item == null)
            {
                return;
            }

            fromCell.SetItem(null);
            toCell.SetItem(item);
        }

        private void TryMergeOrSwap(GridCell firstCell, GridCell secondCell)
        {
            MergeItem firstItem = firstCell.CurrentItem;
            MergeItem secondItem = secondCell.CurrentItem;

            if (firstItem == null || secondItem == null)
            {
                return;
            }

            MergeItemSettings firstSettings = firstItem.Settings;
            MergeItemSettings secondSettings = secondItem.Settings;

            if (firstSettings == null || secondSettings == null)
            {
                return;
            }

            if (firstSettings != secondSettings)
            {
                MoveItem(firstCell, secondCell);
                MoveItem(secondCell, firstCell);
                return;
            }

            if (firstItem.Level == secondItem.Level)
            {
                int newLevel = firstItem.Level + 1;

                MergeItemSettings.LevelData levelData = firstSettings.GetByLevel(newLevel);
                if (levelData == null)
                {
                    return;
                }

                score += levelData.ScoreForMerge;

                firstCell.SetItem(null);
                secondCell.SetItem(null);

                firstItem.PlayMergeAnimationAndDestroy();
                secondItem.PlayMergeAnimationAndDestroy();

                StartCoroutine(SpawnItemWithDelay(secondCell, newLevel, firstSettings, 0.15f));
            }
            else
            {
                firstCell.SetItem(secondItem);
                secondCell.SetItem(firstItem);
            }
        }

        private IEnumerator SpawnItemWithDelay(GridCell cell, int level, MergeItemSettings settings, float delay)
        {
            yield return new WaitForSeconds(delay);
            SpawnItemInCell(cell, level, settings);
        }
    }
}