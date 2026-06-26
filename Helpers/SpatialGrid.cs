using System.Collections.Generic;
using SurvivalArena.Constants;

namespace SurvivalArena.Helpers
{
    /// <summary>
    /// Grid tabanlı uzamsal bölümleme. Çarpışma kontrolünü O(n²)'den O(n*k)'ya düşürür.
    /// Pre-allocated hücreler GC baskısını önler.
    /// </summary>
    public class SpatialGrid
    {
        private readonly int _cellSize;
        private readonly int _cols;
        private readonly int _rows;
        private readonly List<int>[] _cells;

        // Geçici sorgu sonuç listesi (allocation önleme)
        private readonly List<int> _queryResult = new(32);

        public SpatialGrid(double mapWidth, double mapHeight, int cellSize)
        {
            _cellSize = cellSize;
            _cols = (int)(mapWidth / cellSize) + 1;
            _rows = (int)(mapHeight / cellSize) + 1;
            _cells = new List<int>[_cols * _rows];
            for (int i = 0; i < _cells.Length; i++)
                _cells[i] = new List<int>(16);
        }

        /// <summary>Tüm hücreleri temizler. Her frame başında çağrılır.</summary>
        public void Clear()
        {
            for (int i = 0; i < _cells.Length; i++)
                _cells[i].Clear();
        }

        /// <summary>Bir nesneyi grid'e ekler.</summary>
        public void Insert(int index, double x, double y, double size)
        {
            int minCol = (int)(x / _cellSize);
            int minRow = (int)(y / _cellSize);
            int maxCol = (int)((x + size) / _cellSize);
            int maxRow = (int)((y + size) / _cellSize);

            minCol = Clamp(minCol, 0, _cols - 1);
            minRow = Clamp(minRow, 0, _rows - 1);
            maxCol = Clamp(maxCol, 0, _cols - 1);
            maxRow = Clamp(maxRow, 0, _rows - 1);

            for (int r = minRow; r <= maxRow; r++)
            {
                for (int c = minCol; c <= maxCol; c++)
                {
                    _cells[r * _cols + c].Add(index);
                }
            }
        }

        /// <summary>Belirtilen bölgedeki tüm indeksleri döndürür. Sonuçlar dahili listede tutulur.</summary>
        public List<int> Query(double x, double y, double size)
        {
            _queryResult.Clear();

            int minCol = (int)(x / _cellSize) - 1;
            int minRow = (int)(y / _cellSize) - 1;
            int maxCol = (int)((x + size) / _cellSize) + 1;
            int maxRow = (int)((y + size) / _cellSize) + 1;

            minCol = Clamp(minCol, 0, _cols - 1);
            minRow = Clamp(minRow, 0, _rows - 1);
            maxCol = Clamp(maxCol, 0, _cols - 1);
            maxRow = Clamp(maxRow, 0, _rows - 1);

            for (int r = minRow; r <= maxRow; r++)
            {
                for (int c = minCol; c <= maxCol; c++)
                {
                    var cell = _cells[r * _cols + c];
                    for (int i = 0; i < cell.Count; i++)
                    {
                        int idx = cell[i];
                        // Duplicate kontrolü (nesne birden fazla hücrede olabilir)
                        if (!_queryResult.Contains(idx))
                            _queryResult.Add(idx);
                    }
                }
            }

            return _queryResult;
        }

        private static int Clamp(int v, int min, int max) =>
            v < min ? min : (v > max ? max : v);
    }
}
