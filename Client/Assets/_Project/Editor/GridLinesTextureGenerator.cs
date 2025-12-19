using UnityEngine;
using UnityEditor;
using System.IO;

namespace SuddenEarthDefense.Editor
{
    /// <summary>
    /// Grid Lines Texture 생성 에디터 도구
    /// Tools > Generate Grid Lines Texture 메뉴에서 실행
    /// </summary>
    public class GridLinesTextureGenerator : EditorWindow
    {
        [MenuItem("Tools/Generate Grid Lines Texture")]
        static void GenerateTexture()
        {
            int width = 512;
            int height = 512;
            int rows = 4;
            int cols = 6;
            int lineThickness = 2; // 격자선 두께 (픽셀)
            
            // Texture 생성
            Texture2D texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
            
            // 배경을 투명하게 초기화
            Color transparent = new Color(0, 0, 0, 0);
            for (int y = 0; y < height; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    texture.SetPixel(x, y, transparent);
                }
            }
            
            // 격자선 색상 (흰색, 반투명)
            Color lineColor = new Color(1f, 1f, 1f, 1f);
            
            // 세로선 그리기 (cols + 1개: 좌측 경계 + cols개 열 구분선)
            for (int i = 0; i <= cols; i++)
            {
                int x = (int)((float)i / cols * width);
                
                // 선 두께만큼 그리기
                for (int offset = -lineThickness / 2; offset <= lineThickness / 2; offset++)
                {
                    int drawX = x + offset;
                    if (drawX >= 0 && drawX < width)
                    {
                        for (int y = 0; y < height; y++)
                        {
                            texture.SetPixel(drawX, y, lineColor);
                        }
                    }
                }
            }
            
            // 가로선 그리기 (rows + 1개: 상단 경계 + rows개 행 구분선)
            for (int i = 0; i <= rows; i++)
            {
                int y = (int)((float)i / rows * height);
                
                // 선 두께만큼 그리기
                for (int offset = -lineThickness / 2; offset <= lineThickness / 2; offset++)
                {
                    int drawY = y + offset;
                    if (drawY >= 0 && drawY < height)
                    {
                        for (int x = 0; x < width; x++)
                        {
                            texture.SetPixel(x, drawY, lineColor);
                        }
                    }
                }
            }
            
            texture.Apply();
            
            // 폴더 생성 (없으면)
            string textureDir = "Assets/_Project/Art/Textures";
            if (!Directory.Exists(textureDir))
            {
                Directory.CreateDirectory(textureDir);
                AssetDatabase.Refresh();
            }
            
            // PNG 파일로 저장
            string path = Path.Combine(textureDir, "GridLines.png");
            byte[] pngData = texture.EncodeToPNG();
            File.WriteAllBytes(path, pngData);
            
            // Asset Database 갱신
            AssetDatabase.ImportAsset(path);
            
            // Texture Import Settings 자동 설정
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.sRGBTexture = true;
                importer.alphaSource = TextureImporterAlphaSource.FromInput;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 512;
                
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            
            // 생성된 Texture 선택
            Object asset = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (asset != null)
            {
                Selection.activeObject = asset;
                EditorGUIUtility.PingObject(asset);
            }
            
            Debug.Log($"Grid Lines Texture 생성 완료: {path}");
            EditorUtility.DisplayDialog("완료", $"Grid Lines Texture가 생성되었습니다!\n경로: {path}", "확인");
        }
        
        /// <summary>
        /// 커스터마이즈 가능한 버전 (추후 확장용)
        /// </summary>
        [MenuItem("Tools/Generate Grid Lines Texture (Custom)")]
        static void ShowWindow()
        {
            EditorWindow.GetWindow<GridLinesTextureGenerator>("Grid Lines Generator");
        }
        
        private int _textureWidth = 512;
        private int _textureHeight = 512;
        private int _rows = 4;
        private int _cols = 6;
        private int _lineThickness = 2;
        private Color _lineColor = Color.white;
        
        private void OnGUI()
        {
            GUILayout.Label("Grid Lines Texture 생성 설정", EditorStyles.boldLabel);
            EditorGUILayout.Space();
            
            _textureWidth = EditorGUILayout.IntField("Texture Width", _textureWidth);
            _textureHeight = EditorGUILayout.IntField("Texture Height", _textureHeight);
            _rows = EditorGUILayout.IntField("Rows", _rows);
            _cols = EditorGUILayout.IntField("Cols", _cols);
            _lineThickness = EditorGUILayout.IntField("Line Thickness", _lineThickness);
            _lineColor = EditorGUILayout.ColorField("Line Color", _lineColor);
            
            EditorGUILayout.Space();
            
            if (GUILayout.Button("Generate Texture"))
            {
                GenerateCustomTexture();
            }
        }
        
        private void GenerateCustomTexture()
        {
            Texture2D texture = new Texture2D(_textureWidth, _textureHeight, TextureFormat.RGBA32, false);
            
            // 배경 투명
            Color transparent = new Color(0, 0, 0, 0);
            for (int y = 0; y < _textureHeight; y++)
            {
                for (int x = 0; x < _textureWidth; x++)
                {
                    texture.SetPixel(x, y, transparent);
                }
            }
            
            // 세로선
            for (int i = 0; i <= _cols; i++)
            {
                int x = (int)((float)i / _cols * _textureWidth);
                for (int offset = -_lineThickness / 2; offset <= _lineThickness / 2; offset++)
                {
                    int drawX = x + offset;
                    if (drawX >= 0 && drawX < _textureWidth)
                    {
                        for (int y = 0; y < _textureHeight; y++)
                        {
                            texture.SetPixel(drawX, y, _lineColor);
                        }
                    }
                }
            }
            
            // 가로선
            for (int i = 0; i <= _rows; i++)
            {
                int y = (int)((float)i / _rows * _textureHeight);
                for (int offset = -_lineThickness / 2; offset <= _lineThickness / 2; offset++)
                {
                    int drawY = y + offset;
                    if (drawY >= 0 && drawY < _textureHeight)
                    {
                        for (int x = 0; x < _textureWidth; x++)
                        {
                            texture.SetPixel(x, drawY, _lineColor);
                        }
                    }
                }
            }
            
            texture.Apply();
            
            string textureDir = "Assets/_Project/Art/Textures";
            if (!Directory.Exists(textureDir))
            {
                Directory.CreateDirectory(textureDir);
                AssetDatabase.Refresh();
            }
            
            string path = Path.Combine(textureDir, "GridLines.png");
            byte[] pngData = texture.EncodeToPNG();
            File.WriteAllBytes(path, pngData);
            
            AssetDatabase.ImportAsset(path);
            
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                importer.textureType = TextureImporterType.Default;
                importer.sRGBTexture = true;
                importer.alphaSource = TextureImporterAlphaSource.FromInput;
                importer.alphaIsTransparency = true;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.filterMode = FilterMode.Bilinear;
                importer.textureCompression = TextureImporterCompression.Uncompressed;
                importer.maxTextureSize = 512;
                
                AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);
            }
            
            Object asset = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (asset != null)
            {
                Selection.activeObject = asset;
                EditorGUIUtility.PingObject(asset);
            }
            
            Debug.Log($"Grid Lines Texture 생성 완료: {path}");
            EditorUtility.DisplayDialog("완료", $"Grid Lines Texture가 생성되었습니다!\n경로: {path}", "확인");
        }
    }
}

