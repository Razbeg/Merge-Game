using UnityEngine;

namespace MiniIT.MERGE
{
    public struct GridPosition
    {
        public int X { get; }

        public int Y { get; }

        public GridPosition(int x, int y)
        {
            X = x;
            Y = y;
        }

        public Vector3 ToWorld(float y = 0.0f)
        {
            return new Vector3(X, y, Y);
        }
    }
}