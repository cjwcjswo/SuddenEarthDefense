# Unity 에디터 설정 가이드 - 그리드 타일 및 경계선

## 개요

이 문서는 Unity 에디터에서 그리드 타일 텍스처와 경계선 텍스처를 분리하여 설정하는 방법을 설명합니다.

## 구조 개요

- **GridTiles**: 타일 텍스처가 적용된 GameObject (항상 표시)
- **GridLines**: 경계선 텍스처가 적용된 GameObject (드래그 시에만 표시)

---

## 1. 타일 텍스처 준비

### 1.1 타일 텍스처 Import

1. **타일 텍스처 파일 준비**
   - 타일 텍스처 이미지 파일 (PNG, JPG 등)
   - 권장 크기: 512x512 또는 1024x1024
   - 예: `Assets/_Project/Art/Textures/TileTexture.png`

2. **텍스처 Import Settings**
   ```
   Project 창에서 타일 텍스처 선택
   → Inspector → Texture Import Settings:
     - Texture Type: Default
     - sRGB (Color Texture): 체크
     - Alpha Source: None (투명도 없으면)
     - Wrap Mode: Repeat (타일링)
     - Filter Mode: Bilinear
     - Max Size: 1024 (또는 텍스처 크기에 맞게)
   ```

### 1.2 타일 Material 생성

1. **Material 생성**
   ```
   Assets/_Project/Art/Materials/ 폴더에서
   → 우클릭 → Create → Material
   → 이름: TileMaterial
   ```

2. **Material 설정**
   ```
   Inspector → Material Settings:
     - Shader: Universal Render Pipeline/Lit (또는 Unlit)
     - Base Map: 타일 텍스처 할당
     - Surface Type: Opaque (또는 Transparent)
     - Metallic: 0
     - Smoothness: 0.3 (원하는 대로)
   ```

---

## 2. 경계선 텍스처 준비

### 2.1 경계선 텍스처 생성

1. **GridLinesTextureGenerator 사용**
   ```
   Unity 메뉴 → Tools → Generate Grid Lines Texture
   → 자동으로 경계선 텍스처 생성
   → 경로: Assets/_Project/Art/Textures/GridLines.png
   ```

2. **또는 수동 생성**
   - 4x6 그리드에 맞는 경계선 텍스처를 외부 도구로 제작
   - 투명 배경에 흰색 경계선

### 2.2 경계선 Material 생성

1. **Material 생성**
   ```
   Assets/_Project/Art/Materials/ 폴더에서
   → 우클릭 → Create → Material
   → 이름: GridLinesMaterial
   ```

2. **Material 설정**
   ```
   Inspector → Material Settings:
     - Shader: Universal Render Pipeline/Lit (또는 Unlit)
     - Base Map: GridLines.png 할당
     - Surface Type: Transparent
     - Rendering Mode: Transparent
     - Metallic: 0
     - Smoothness: 0
   ```

---

## 3. FieldManager 설정

### 3.1 FieldManager GameObject 선택

1. **Scene에서 FieldManager 찾기**
   ```
   Hierarchy에서 FieldManager GameObject 선택
   ```

2. **Inspector 확인**
   ```
   Inspector → FieldManager 컴포넌트 확인
   ```

### 3.2 Grid Settings 설정

1. **Grid Parent 설정**
   ```
   Grid Settings:
     - Grid Parent: (선택사항) 그리드가 생성될 부모 Transform
     - 비어있으면 FieldManager의 Transform 사용
   ```

### 3.3 Grid Textures 설정

1. **타일 Material 할당**
   ```
   Grid Textures:
     - Tile Material: TileMaterial 드래그 앤 드롭
   ```

2. **타일 텍스처 할당**
   ```
   - Tile Texture: 타일 텍스처 파일 드래그 앤 드롭
   ```

3. **경계선 Material 할당**
   ```
   - Grid Lines Material: GridLinesMaterial 드래그 앤 드롭
   ```

4. **경계선 텍스처 할당**
   ```
   - Grid Lines Texture: GridLines.png 드래그 앤 드롭
   ```

5. **타일링 설정**
   ```
   - Tile Tiling: X: 4, Y: 4 (4x6 그리드에 맞춰)
   ```

6. **Alpha 설정**
   ```
   - Grid Lines Alpha: 0.5 (드래그 시 표시될 투명도)
   ```

---

## 4. 최종 설정 체크리스트

### 필수 설정

- [ ] 타일 텍스처 Import 완료
- [ ] TileMaterial 생성 및 타일 텍스처 할당
- [ ] GridLinesMaterial 생성 및 경계선 텍스처 할당
- [ ] FieldManager의 Tile Material 필드에 TileMaterial 할당
- [ ] FieldManager의 Tile Texture 필드에 타일 텍스처 할당
- [ ] FieldManager의 Grid Lines Material 필드에 GridLinesMaterial 할당
- [ ] FieldManager의 Grid Lines Texture 필드에 경계선 텍스처 할당
- [ ] Tile Tiling 설정 (4, 4)

### 선택 설정

- [ ] Grid Lines Alpha 조정 (기본값: 0.5)
- [ ] 타일 Material의 Metallic/Smoothness 조정
- [ ] 경계선 Material의 색상 조정

---

## 5. 테스트 방법

### 5.1 Play 모드 테스트

1. **Play 모드 진입**
   ```
   Unity 에디터에서 Play 버튼 클릭
   ```

2. **타일 확인**
   ```
   Scene 뷰에서 그리드 영역 확인
   → 타일 텍스처가 표시되는지 확인
   ```

3. **경계선 확인**
   ```
   유닛을 드래그 시작
   → 경계선이 나타나는지 확인
   → 드래그 종료 시 경계선이 사라지는지 확인
   ```

### 5.2 문제 해결

**문제: 타일이 보이지 않음**
- Tile Material이 할당되었는지 확인
- Tile Texture가 할당되었는지 확인
- Material의 Shader가 올바른지 확인

**문제: 경계선이 보이지 않음**
- Grid Lines Material이 할당되었는지 확인
- Grid Lines Texture가 할당되었는지 확인
- Material의 Surface Type이 Transparent인지 확인

**문제: 타일이 반복되지 않음**
- Tile Tiling 값 확인 (4, 4)
- Material의 Wrap Mode가 Repeat인지 확인

**문제: 경계선과 타일이 겹쳐 보임**
- 정상 동작입니다
- 경계선은 드래그 시에만 표시되므로 문제 없음
- 경계선의 Y 위치가 타일보다 약간 위에 있음 (0.001f)

---

## 6. 고급 설정

### 6.1 타일 텍스처 타일링 조정

```
FieldManager Inspector:
  - Tile Tiling: X, Y 값을 조정
  - 예: (6, 4) → 더 작은 타일
  - 예: (2, 2) → 더 큰 타일
```

### 6.2 경계선 색상 조정

```
GridLinesMaterial Inspector:
  - Base Color: 색상 변경
  - 예: 파란색 경계선 → (0, 0, 1, 1)
```

### 6.3 타일 Material 속성 조정

```
TileMaterial Inspector:
  - Metallic: 0 (비금속)
  - Smoothness: 0.3 (약간 반사)
  - Base Color: 밝기 조정
```

---

## 7. 파일 구조

```
Assets/_Project/
├── Art/
│   ├── Materials/
│   │   ├── TileMaterial.mat
│   │   └── GridLinesMaterial.mat
│   └── Textures/
│       ├── TileTexture.png
│       └── GridLines.png
└── Scripts/
    └── Game/
        └── FieldManager.cs
```

---

## 8. 주의사항

1. **Material 인스턴스**
   - FieldManager는 Material 인스턴스를 생성하여 원본 Material을 수정하지 않음
   - 런타임에 Alpha 조정 가능

2. **텍스처 크기**
   - 타일 텍스처는 타일링되므로 작은 크기로도 충분
   - 경계선 텍스처는 전체 그리드 크기에 맞춰야 함

3. **렌더링 순서**
   - 타일이 먼저 렌더링되고 경계선이 위에 렌더링됨
   - 경계선의 Y 위치가 타일보다 약간 위 (0.001f)

4. **성능**
   - 두 개의 Quad만 사용하므로 성능 영향 최소
   - Material 인스턴스는 메모리를 약간 사용

---

## 9. 완료 확인

설정이 완료되면:

1. **Scene 뷰에서 확인**
   - Play 모드 없이도 타일이 보여야 함
   - 경계선은 평소에 보이지 않아야 함

2. **Play 모드에서 확인**
   - 타일이 정상적으로 표시됨
   - 드래그 시 경계선이 나타남
   - 드래그 종료 시 경계선이 사라짐

3. **타일링 확인**
   - 타일 텍스처가 4x6 그리드에 맞게 반복됨
   - 경계선이 그리드 경계에 정확히 맞음

이제 이쁜 타일 텍스처와 경계선을 함께 사용할 수 있습니다!

