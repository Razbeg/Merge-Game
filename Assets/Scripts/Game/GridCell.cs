using UnityEngine;

namespace MiniIT.MERGE
{
    public class GridCell : MonoBehaviour
    {
        [SerializeField]
        private GameObject highlight = null;

        public GridPosition Position { get; private set; }

        public MergeItem CurrentItem { get; private set; }

        public bool IsEmpty
        {
            get { return CurrentItem == null; }
        }

        public void Init(GridPosition position)
        {
            Position = position;
            name = "Cell_" + position.X + "_" + position.Y;
            transform.position = position.ToWorld();
        }

        public void SetItem(MergeItem item)
        {
            CurrentItem = item;

            if (item != null)
            {
                item.SetPosition(Position);
            }
        }

        public void Highlight(bool value)
        {
            highlight.SetActive(value);
        }
    }
}