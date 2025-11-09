# 🎮 Setup Unity - Boxtox-Craft

## Krok 1: Otwórz projekt w Unity

1. Otwórz **Unity Hub**
2. Kliknij **Add** → **Add project from disk**
3. Wybierz folder `minecraft_boxtox`
4. Unity automatycznie zaimportuje projekt

## Krok 2: Konfiguracja URP (Universal Render Pipeline)

### A. Zainstaluj URP Package

1. Otwórz **Window** → **Package Manager**
2. W lewym górnym rogu zmień na **Unity Registry**
3. Znajdź **Universal RP** i kliknij **Install**

### B. Stwórz URP Asset

1. **Assets** → **Create** → **Rendering** → **URP Asset (with Universal Renderer)**
2. Nazwij go `UniversalRPAsset`
3. **Edit** → **Project Settings** → **Graphics**
4. Przeciągnij `UniversalRPAsset` do pola **Scriptable Render Pipeline Settings**

### C. Stwórz Quality Settings

1. **Edit** → **Project Settings** → **Quality**
2. Dla każdego quality level ustaw `UniversalRPAsset` jako Render Pipeline Asset

## Krok 3: Konfiguracja Android Build

1. **File** → **Build Settings**
2. Wybierz **Android** → **Switch Platform**
3. Kliknij **Player Settings...**

### Player Settings - Android:

**Other Settings:**
- Package Name: `com.yourname.boxtoxcraft`
- Minimum API Level: `Android 7.0 (API level 24)`
- Target API Level: `Automatic (highest installed)`
- Scripting Backend: `IL2CPP`
- Target Architectures: ✅ `ARM64` (obowiązkowe dla Google Play)

**Resolution and Presentation:**
- Default Orientation: `Landscape Left`
- Allowed Orientations: `Landscape Left`, `Landscape Right`

**Identification:**
- Version: `0.1.0`
- Bundle Version Code: `1`

## Krok 4: Stwórz Scenę Główną

### A. Stwórz główną scenę gry

1. **File** → **New Scene** → **Basic (Built-in)**
2. Zapisz jako `Assets/Scenes/MainGame.unity`

### B. Setup GameManager

1. **GameObject** → **Create Empty** → nazwij `GameManager`
2. Dodaj komponent `GameManager` (Assets/Scripts/Core/GameManager.cs)
3. W Inspectorze GameManagera ustaw:
   - World Seed: `12345` (lub dowolny)
   - Render Distance: `8`
   - Target Frame Rate: `60`

### C. Stwórz Player Prefab

1. **GameObject** → **3D Object** → **Capsule** → nazwij `Player`
2. Dodaj komponenty:
   - `CharacterController` (Height: 2, Radius: 0.5)
   - `PlayerController` (Assets/Scripts/Player/PlayerController.cs)
   - `PlayerInventory` (Assets/Scripts/Player/PlayerInventory.cs)

3. Dodaj kamerę:
   - **GameObject** → **Camera** → przeciągnij jako child Player
   - Pozycja: `(0, 0.8, 0)`
   - Tag: `MainCamera`

4. W PlayerController przypisz:
   - Player Camera: przeciągnij kamerę
   - Walk Speed: `5`
   - Sprint Speed: `8`
   - Jump Force: `8`
   - Reach: `5`

5. Zapisz jako Prefab: przeciągnij Player do `Assets/Prefabs/Player.prefab`
6. Usuń z sceny (zostanie zespawnowany przez GameManager)

### D. Setup GameManager References

W GameManager przypisz:
- Player Prefab: `Assets/Prefabs/Player.prefab`
- World Generator: automatycznie utworzy się przy starcie
- Chunk Manager: automatycznie utworzy się przy starcie

## Krok 5: Stwórz BlockDatabase

### A. Stwórz folder Resources

1. W Assets stwórz folder `Resources`

### B. Stwórz BlockDatabase asset

1. **Assets/Resources/** → **Create** → **BoxtoxCraft** → **Block Database**
2. Nazwij `BlockDatabase`

### C. Stwórz BlockData assety

Dla każdego typu bloku stwórz BlockData:

1. **Assets** → **Create** → **BoxtoxCraft** → **Block Data**
2. Przykład dla **Grass**:
   - Block Type: `Grass`
   - Block Name: `Grass`
   - Is Solid: ✅
   - Hardness: `0.6`
   - Drop Type: `Dirt`
   - Drop Count: `(1, 1)`

Stwórz minimum te bloki:
- Air (is solid: ❌, is transparent: ✅)
- Grass (drop: Dirt)
- Dirt
- Stone (hardness: 1.5)
- Sand (hardness: 0.5)
- OakLog (hardness: 2.0)
- OakPlanks (hardness: 2.0)
- Glass (is transparent: ✅)
- Water (is solid: ❌, is transparent: ✅, is liquid: ✅)

### D. Przypisz BlockData do BlockDatabase

1. Otwórz `BlockDatabase` asset
2. Ustaw rozmiar listy `Block Data List` na liczbę bloków
3. Przeciągnij wszystkie BlockData assety do listy

## Krok 6: Stwórz Material dla chunków

1. **Assets/Materials** → **Create** → **Material** → nazwij `BlockMaterial`
2. Shader: `Universal Render Pipeline/Lit`
3. Base Map: (tekstura zostanie dodana później)

W ChunkManager (GameObject w scenie) przypisz:
- Chunk Material: `BlockMaterial`

## Krok 7: Test w Editor

1. Kliknij **Play** ▶️
2. Powinieneś zobaczyć:
   - Gracz spawn'owany na wysokości
   - Generowanie chunków wokół gracza
   - Płaski teren (na razie bez Perlin noise)

### Kontrolki testowe (PC):
- **WASD** - ruch
- **Spacja** - skok
- **Shift** - sprint
- **Mysz** - rozglądanie
- **Scroll** - zmiana slotu hotbara
- **1-9** - bezpośredni wybór slotu

## Krok 8: Test na urządzeniu Android

### A. Build Settings

1. **File** → **Build Settings**
2. **Add Open Scenes** (dodaj MainGame.unity)
3. Platform: **Android**

### B. Build APK

1. Kliknij **Build**
2. Wybierz lokalizację (np. `Builds/BoxtoxCraft.apk`)
3. Poczekaj na build (może zająć kilka minut)

### C. Instalacja na urządzeniu

**Opcja 1: USB**
```bash
adb install Builds/BoxtoxCraft.apk
```

**Opcja 2: Manual**
- Prześlij APK na telefon
- Zainstaluj (wymaga "Unknown sources" w ustawieniach)

## Krok 9: Optymalizacja (opcjonalne)

### Dla lepszej wydajności:

1. **Edit** → **Project Settings** → **Quality**
   - Shadows: `Hard Shadows Only`
   - Shadow Distance: `50`
   - Anti Aliasing: `2x Multi Sampling`

2. **URP Asset Settings:**
   - Rendering Path: `Forward`
   - Depth Texture: ✅
   - Opaque Texture: ❌
   - HDR: ❌
   - MSAA: `2x`

3. **Project Settings** → **Player** → **Other Settings**
   - Managed Stripping Level: `Medium`
   - Vertex Compression: `Mixed`

## 🐛 Troubleshooting

### Błąd: "BlockDatabase not found in Resources"
- Upewnij się że BlockDatabase jest w folderze `Assets/Resources/`
- Nazwa pliku musi być dokładnie `BlockDatabase`

### Chunks nie generują się
- Sprawdź Console (Ctrl+Shift+C) czy są błędy
- Upewnij się że GameManager ma przypisany Player Prefab
- Sprawdź czy WorldGenerator i ChunkManager zostały utworzone

### Niska wydajność w Editor
- To normalne - Editor jest wolniejszy
- Test na rzeczywistym urządzeniu da lepsze wyniki
- Zmniejsz Render Distance do 4-6 dla testów

### Gracz spada w nieskończoność
- Chunki generują się za wolno
- Zwiększ `maxChunksPerFrame` w ChunkManager do 4-5
- Lub spawn'uj gracza niżej (y=80 zamiast y=100)

## ✅ Checklist Setup

- [ ] Unity 2022 LTS zainstalowane
- [ ] URP zainstalowane i skonfigurowane
- [ ] Android Build Support zainstalowany
- [ ] Projekt otwarty w Unity
- [ ] MainGame scena stworzona
- [ ] GameManager setup
- [ ] Player prefab stworzony
- [ ] BlockDatabase stworzony z minimum 10 blokami
- [ ] BlockMaterial przypisany
- [ ] Test w Editor działa
- [ ] APK zbudowany (opcjonalnie)

## 📚 Następne kroki

Po ukończeniu setup:
1. Dodaj tekstury dla bloków (64x64 pixel art)
2. Stwórz UI (Hotbar, health bar, pause menu)
3. Dodaj system craftingu
4. Zaimplementuj lighting system
5. Dodaj particle effects

---

**Potrzebujesz pomocy?** Zobacz `README.md` lub `Boxtox-Craft_AI_Brief.md`
