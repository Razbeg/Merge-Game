using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace MiniIT.MERGE
{
    [CreateAssetMenu(menuName = "Merge/Item Settings", fileName = "MergeItemSettings")]
    public class MergeItemSettings : ScriptableObject
    {
        [System.Serializable]
        public class LevelData
        {
            public int Level = 0;
            public Sprite Icon;
            public int ScoreForMerge = 0;
        }

        [SerializeField]
        private List<LevelData> levels = null;

        public LevelData GetByLevel(int level)
        {
            if (levels == null)
            {
                return null;
            }

            return levels.FirstOrDefault(levelData => levelData.Level == level);
        }
    }
}