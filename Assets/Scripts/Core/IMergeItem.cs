using System;

namespace MiniIT.MERGE
{
    public interface IMergeItem
    {
        int Level { get; }

        GridPosition Position { get; }

        event Action<IMergeItem> LevelChanged;

        void Init(GridPosition position, int level);

        void SetPosition(GridPosition position);

        void Upgrade();
    }
}