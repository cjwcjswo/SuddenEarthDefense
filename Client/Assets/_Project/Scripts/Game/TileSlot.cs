using UnityEngine;
using SuddenEarthDefense.Common.GameLogic;

namespace SuddenEarthDefense.Game
{
    public class TileSlot : MonoBehaviour
    {
        public int Row { get; private set; }
        public int Col { get; private set; }
        public int GridIndex { get; private set; }

        [SerializeField] private Color _highlightColor = Color.green;
        [SerializeField] private float _highlightYOffset = 0.01f; // Grid Lines 위에 표시하기 위한 Y 오프셋

        private GameObject _highlightQuad; // 하이라이트용 Quad (동적 생성)
        private Renderer _highlightRenderer;
        private Material _highlightMaterial;
        private float _tileSize = RectGridUtils.CellSize; // 타일 크기

        public void Initialize(int row, int col, float tileSize = RectGridUtils.CellSize)
        {
            Row = row;
            Col = col;
            GridIndex = RectGridUtils.GetGridIndex(row, col);
            _tileSize = tileSize;
            
            // 하이라이트용 Quad 생성 (필요할 때만 표시)
            CreateHighlightQuad();
            
            SetHighlight(false);
        }

        private void CreateHighlightQuad()
        {
            // 하이라이트용 작은 Quad 생성
            _highlightQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            _highlightQuad.name = $"TileHighlight_{Row}_{Col}";
            _highlightQuad.transform.SetParent(transform);
            _highlightQuad.transform.localPosition = Vector3.up * _highlightYOffset;
            _highlightQuad.transform.localRotation = Quaternion.Euler(90, 0, 0); // XZ 평면에 배치
            _highlightQuad.transform.localScale = new Vector3(_tileSize, _tileSize, 1f); // 타일 크기에 맞춤
            
            // Collider 제거
            Destroy(_highlightQuad.GetComponent<Collider>());
            
            // Material 설정
            _highlightRenderer = _highlightQuad.GetComponent<Renderer>();
            _highlightMaterial = new Material(Shader.Find("Standard"));
            _highlightMaterial.color = _highlightColor;
            _highlightMaterial.SetFloat("_Mode", 2); // Fade mode
            _highlightMaterial.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            _highlightMaterial.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            _highlightMaterial.SetInt("_ZWrite", 0);
            _highlightMaterial.DisableKeyword("_ALPHATEST_ON");
            _highlightMaterial.EnableKeyword("_ALPHABLEND_ON");
            _highlightMaterial.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            _highlightMaterial.renderQueue = 3000;
            _highlightRenderer.material = _highlightMaterial;
            
            // 초기에는 비활성화
            _highlightQuad.SetActive(false);
        }

        public void SetHighlight(bool highlight)
        {
            if (_highlightQuad != null)
            {
                _highlightQuad.SetActive(highlight);
                
                if (highlight && _highlightMaterial != null)
                {
                    // 하이라이트 시 반투명하게 표시
                    Color color = _highlightColor;
                    color.a = 0.5f;
                    _highlightMaterial.color = color;
                }
            }
        }

        private void OnDestroy()
        {
            if (_highlightMaterial != null)
            {
                Destroy(_highlightMaterial);
            }
        }
    }
}

