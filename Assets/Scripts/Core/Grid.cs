using System.Collections;
using System.Collections.Generic;

namespace MiniIT.MERGE
{
    public class Grid<T> : IEnumerable<T> where T : class
    {
        private readonly T[,] data = null;

        public int Width { get; private set; }

        public int Height { get; private set; }

        public Grid(int width, int height)
        {
            Width = width;
            Height = height;

            data = new T[width, height];
        }

        public T this[int x, int y]
        {
            get { return data[x, y]; }
            set { data[x, y] = value; }
        }

        public IEnumerator<T> GetEnumerator()
        {
            for (int y = 0; y < Height; y++)
            {
                for (int x = 0; x < Width; x++)
                {
                    yield return data[x, y];
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}