using UnityEngine;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Game
{
    public class BenchSlot : MonoBehaviour
    {
        public int BenchIndex { get; private set; }
        public int Row => -1; // 대기석은 Row = -1로 구분
        public int Col => BenchIndex; // 대기석은 Col = BenchIndex

        [SerializeField] private Renderer _renderer;
        [SerializeField] private Color _defaultColor = Color.gray;
        [SerializeField] private Color _highlightColor = Color.yellow;

        public void Initialize(int benchIndex)
        {
            BenchIndex = benchIndex;
            
            if (_renderer == null)
                _renderer = GetComponent<Renderer>();
            
            SetHighlight(false);
        }

        public void SetHighlight(bool highlight)
        {
            if (_renderer != null)
            {
                _renderer.material.color = highlight ? _highlightColor : _defaultColor;
            }
        }
    }
}

