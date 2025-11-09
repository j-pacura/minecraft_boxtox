# BOXTOX-CRAFT - Brief Projektowy dla AI

## KONTEKST PROJEKTU

Jesteś zaawansowanym AI asystentem pomagającym w stworzeniu gry mobilnej **Boxtox-Craft** - gry voxelowej w stylu Minecraft na platformę Android.

---

## CELE PROJEKTU

### Cel Główny
Stworzenie w pełni funkcjonalnej gry mobilnej typu "sandbox survival/creative" z mechanikami budowania, kopania i eksploracji proceduralnie generowanego świata 3D.

### Platforma
- **Target**: Android (API 24+, Android 7.0+)
- **Urządzenia**: Mid-range i high-end smartphones/tablets
- **Orientacja**: Landscape (pozioma)

### Nazwa
**Boxtox-Craft**

---

## STACK TECHNOLOGICZNY

### Silnik
**Unity Engine** (2022 LTS lub nowszy)
- Universal Render Pipeline (URP) dla lepszej grafiki mobilnej
- C# jako język programowania
- Android Build Support

### Alternatywa
Godot Engine 4.x (jeśli preferowany open-source)

---

## CORE FEATURES - PRIORYTET 1 (MVP)

### 1. Świat Voxelowy
```
- System chunków (16x16x256 bloków)
- Generowanie proceduralne (Perlin/Simplex Noise)
- Minimum 5 biomów: równiny, góry, lasy, pustynie, oceany
- Nieskończony świat (generowanie on-demand)
- Jaskinie i struktury podziemne
```

### 2. System Bloków
```
Typy bloków (minimum 25-30):
├── Naturalne: ziemia, trawa, kamień, piasek, żwir, glina
├── Drewno: dąb, brzoza, świerk (log + planks)
├── Rudy: węgiel, żelazo, złoto, diament, redstone
├── Płyny: woda, lawa
├── Dekoracyjne: szkło, cegły, kamienne cegły, wool
└── Liście, kwiaty, trawa wysoka

Właściwości:
- Tekstury per-face (6 stron)
- Przezroczystość (szkło, woda, liście)
- Twardość (czas kopania)
- Wymagane narzędzie
- Drops (co wypada po zniszczeniu)
- Dźwięki (breaking, placing, stepping)
```

### 3. Postać Gracza
```
Model 3D:
- Minecraft-style (blocky character)
- Części: head, body, arms, legs
- Animacje: idle, walk, run, jump, mine, place

Fizyka:
- Gravity, collision detection
- Walking, sprinting, jumping
- Swimming (w wodzie)
- Falling damage

Kontrola:
- FPP (First Person Perspective)
- Touch controls: virtual joystick + camera drag
- Opcjonalnie: gyroscope dla kamery
```

### 4. Mechaniki Podstawowe
```
Kopanie bloków:
- Long-press na bloku
- Animacja pęknięć (crack stages)
- Particle effects
- Drops do inwentarza
- Czas kopania zależy od narzędzia

Stawianie bloków:
- Tap na powierzchni
- Range check (4-6 bloków)
- Collision check (nie w graczu)
- Audio + visual feedback
```

### 5. Inwentarz i Ekwipunek
```
Struktura:
- Hotbar: 9 slotów (quick access)
- Główny inwentarz: 27 slotów
- Drag & drop interface
- Stack size: 64 items

Funkcje:
- Item selection
- Item transfer
- Stack splitting
- Item dropping
```

### 6. System Craftingu
```
Crafting Table:
- Siatka 3x3
- Receptury (recipes)
- Pattern-based crafting

Kategorie:
├── Narzędzia: kilof, siekiera, łopata, motyka
├── Broń: miecz, łuk (opcjonalnie)
├── Zbroja: hełm, napierśnik, spodnie, buty
└── Bloki budowlane: deski, cegły, etc.

Tiers: Drewno → Kamień → Żelazo → Złoto → Diament
```

---

## CORE FEATURES - PRIORYTET 2 (Post-MVP)

### 7. Tryby Gry
```
Creative Mode:
- Lot (double-tap jump)
- Nieograniczone zasoby
- Nieśmiertelność
- Instant breaking blocks

Survival Mode:
- Health: 20 HP (10 serc)
- Hunger: 20 points (10 icons)
- Damage sources: fall, drowning, lava, mobs
- Respawn system
```

### 8. Day/Night Cycle
```
- 20-minutowy cykl (10 min dzień, 7 min noc, 3 min sunrise/sunset)
- Dynamiczne oświetlenie
- Skybox z animowanym słońcem/księżycem
- Gwiazdy w nocy
```

### 9. Źródła Światła
```
- Słońce (natural light)
- Pochodnie (torch)
- Lava glow
- Glowstone
- Light propagation (15 levels)
- Smooth lighting
```

### 10. Potwory i Zwierzęta (Opcjonalnie)
```
Zwierzęta (peaceful):
- Krowa, owca, kurczak, świnia
- AI: wandering, breeding
- Drops: meat, wool, feathers

Potwory (hostile):
- Zombie, skeleton, spider, creeper
- Spawning: noc + dark places
- AI: pathfinding, attacking
- Drops: gunpowder, bones, string
```

---

## WYMAGANIA GRAFICZNE

### Styl Wizualny
```
✓ Low-poly voxel aesthetic
✓ Pixel-art tekstury (64x64 lub 128x128 px)
✓ Ostre krawędzie, bez smooth curves
✓ Bright, colorful palette
✓ Stylizacja Minecraft-like ale unikalna
```

### Rendering Features
```
Must-Have:
- Real-time shadows (optimized)
- Smooth lighting (light interpolation)
- Ambient Occlusion (subtle)
- Water shader (transparency + reflection)
- Sky gradient + clouds
- Fog (distance culling effect)

Nice-to-Have:
- God rays (volumetric lighting)
- Screen-space reflections (water)
- Bloom effect (subtle)
- Color grading
```

### Particle Systems
```
- Block breaking particles
- Walking dust
- Water splash
- Smoke (torches, lava)
- Листья falling (autumn)
```

### Optymalizacja Renderingu
```
KRYTYCZNE:
1. Frustum Culling - tylko widoczne chunki
2. Occlusion Culling - tylko zewnętrzne faces bloków
3. Greedy Meshing - łączenie identycznych faces
4. Texture Atlasing - jedna duża tekstura zamiast wielu
5. LOD System - simplifikacja w oddali
6. Mobile-optimized shaders
7. Draw call batching
8. Object pooling

Target: 30-60 FPS na średnich urządzeniach
```

---

## UI/UX MOBILNY

### HUD (Heads-Up Display)
```
Elementy:
- Hotbar (bottom center)
- Health bar (top left)
- Hunger bar (top right)
- Crosshair (center)
- Touch controls (bottom corners)

Wymagania:
- Przezroczystość (nie zasłaniać widoku)
- Duże przyciski (min 48x48dp)
- Responsive layout
- Touch feedback (visual + haptic)
```

### Kontrolki Dotykowe
```
Layout:
├── Left: Virtual Joystick (movement)
├── Right: Camera drag area
├── Bottom-right: Jump button
├── Bottom-left: Crouch/Sprint button
└── Center: Mine/Place (context-sensitive)

Features:
- Customizable positions
- Size adjustment
- Opacity control
- Button combinations (sprint-jump)
```

### Menu System
```
Main Menu:
- Play (New World / Load World)
- Settings
- Skins
- About

Pause Menu:
- Resume
- Settings
- Save & Quit

Settings:
- Graphics (Low/Med/High)
- Controls (sensitivity, layout)
- Audio (music, SFX volume)
- Language
```

---

## ARCHITEKTURA KODU

### Core Systems

```csharp
// 1. GAME MANAGER (Singleton)
GameManager.cs
├── Initialize game systems
├── Scene management
├── Save/Load game state
└── Settings management

// 2. WORLD GENERATION
WorldGenerator.cs
├── Seed-based generation
├── Biome selection (Perlin noise)
├── Height map generation
├── Structure placement
└── Cave generation

// 3. CHUNK MANAGER
ChunkManager.cs
├── Chunk loading/unloading (based on player position)
├── Chunk pool (object pooling)
├── Mesh generation queue
├── Chunk serialization (save/load)
└── Neighboring chunk references

// 4. CHUNK
Chunk.cs
├── Block data array [16,256,16]
├── GenerateTerrain()
├── GenerateMesh() - greedy meshing
├── SetBlock(x,y,z, type)
├── GetBlock(x,y,z)
└── Save/Load data

// 5. BLOCK SYSTEM
Block.cs (struct)
├── BlockType enum
├── Position
└── Metadata

BlockDatabase.cs (ScriptableObject)
├── Dictionary<BlockType, BlockData>
└── Block properties

// 6. PLAYER CONTROLLER
PlayerController.cs
├── Input handling (mobile)
├── Movement (walk, sprint, jump, fly)
├── Block interaction (mining, placing)
├── Camera control
└── Animation triggers

PlayerInventory.cs
├── Item arrays
├── Selected slot
├── Add/Remove items
└── Crafting logic

// 7. UI SYSTEM
UIManager.cs
├── Show/Hide menus
├── Update HUD
└── Touch input routing

InventoryUI.cs
├── Slot rendering
├── Drag & drop
└── Item tooltip

// 8. RENDERING
BlockRenderer.cs
├── Texture atlas
├── Face visibility check
├── Mesh building
└── Material assignment

LightingSystem.cs
├── Light propagation (BFS)
├── Block light vs Sky light
└── Update neighboring chunks
```

### Data Structures

```csharp
// Block Data
public struct Block
{
    public BlockType type;
    public byte lightLevel;
}

public enum BlockType : byte
{
    Air = 0,
    Grass = 1,
    Dirt = 2,
    Stone = 3,
    // ... 30+ types
}

[CreateAssetMenu]
public class BlockData : ScriptableObject
{
    public string blockName;
    public bool isSolid;
    public bool isTransparent;
    public float hardness;
    public Texture2D[] textures; // top, bottom, sides
    public AudioClip breakSound;
    public GameObject particlePrefab;
}

// Chunk Coordinate
public struct ChunkCoord
{
    public int x, z;
    
    public ChunkCoord(int x, int z)
    {
        this.x = x;
        this.z = z;
    }
}

// Item Stack
public class ItemStack
{
    public BlockType itemType;
    public int count;
    
    public ItemStack(BlockType type, int count = 1)
    {
        itemType = type;
        this.count = Mathf.Min(count, 64);
    }
}
```

---

## ALGORYTMY KLUCZOWE

### 1. Generowanie Terenu (Perlin Noise)
```csharp
float GenerateHeight(int worldX, int worldZ)
{
    // Multi-octave Perlin noise
    float scale = 0.01f;
    float height = 0;
    float amplitude = 1;
    float frequency = 1;
    
    for(int i = 0; i < 4; i++)
    {
        float x = worldX * scale * frequency;
        float z = worldZ * scale * frequency;
        float noise = Mathf.PerlinNoise(x + seed, z + seed);
        
        height += noise * amplitude;
        amplitude *= 0.5f;
        frequency *= 2f;
    }
    
    return height * 64 + 64; // Height range: 0-128
}
```

### 2. Greedy Meshing (Optymalizacja)
```
Algorithm:
1. Dla każdego bloku w chunku:
   2. Sprawdź każdą z 6 ścian
   3. Jeśli sąsiad jest air/transparent:
      4. Dodaj face do meshing queue
      5. Próbuj rozszerzyć face w X i Z (greedy)
      6. Dodaj zoptymalizowany quad do mesh
7. Combine wszystkie quads w jeden mesh
8. Assign to MeshFilter
```

### 3. Light Propagation (BFS)
```
Algorithm:
1. Queue wszystkich light sources (torch, lava, sun)
2. Dla każdego source:
   3. Light level = 15
   4. BFS spread do sąsiadów:
      5. newLight = currentLight - 1
      6. Jeśli newLight > existing light:
         7. Update block light
         8. Add to queue
9. Update mesh color/shader dla smooth lighting
```

### 4. Chunk Loading (Distance-Based)
```csharp
void UpdateChunks()
{
    ChunkCoord playerChunk = GetChunkCoord(player.position);
    
    // Load chunks w render distance
    for(int x = -renderDistance; x <= renderDistance; x++)
    {
        for(int z = -renderDistance; z <= renderDistance; z++)
        {
            ChunkCoord coord = new ChunkCoord(
                playerChunk.x + x, 
                playerChunk.z + z
            );
            
            if(!loadedChunks.ContainsKey(coord))
            {
                LoadChunk(coord);
            }
        }
    }
    
    // Unload dalej chunks
    foreach(var chunk in loadedChunks.Values.ToList())
    {
        float distance = Vector2.Distance(
            new Vector2(chunk.coord.x, chunk.coord.z),
            new Vector2(playerChunk.x, playerChunk.z)
        );
        
        if(distance > renderDistance + 2)
        {
            UnloadChunk(chunk.coord);
        }
    }
}
```

---

## SAVE SYSTEM

### World Data Structure
```json
{
  "worldName": "My World",
  "seed": 123456789,
  "gameMode": "survival",
  "createdDate": "2025-01-15",
  "playTime": 3600,
  "player": {
    "position": {"x": 100, "y": 70, "z": 200},
    "rotation": {"x": 0, "y": 45, "z": 0},
    "health": 20,
    "hunger": 18,
    "inventory": [
      {"slot": 0, "type": "stone", "count": 64},
      {"slot": 1, "type": "wood_planks", "count": 32}
    ]
  },
  "modifiedChunks": [
    {
      "coord": {"x": 0, "z": 0},
      "blocks": "compressed_binary_data"
    }
  ]
}
```

### Serialization Strategy
```
1. Tylko zmodyfikowane chunki są zapisywane
2. Kompresja danych (GZIP lub LZ4)
3. Incremental saves (co 5 minut lub na pause)
4. Auto-save przed quit
5. World folder structure:
   /worlds/
     /WorldName/
       world.json (metadata)
       player.dat (player data)
       /chunks/
         chunk_0_0.dat
         chunk_0_1.dat
```

---

## PERFORMANCE TARGETS

### Frame Rate
```
High-end devices:  60 FPS
Mid-range devices: 45 FPS
Low-end devices:   30 FPS
```

### Memory
```
RAM usage:        < 1 GB
APK size:         < 150 MB
Texture memory:   < 200 MB
Mesh memory:      < 100 MB
```

### Battery Life
```
Target: 2+ hours continuous gameplay
- Limit draw calls < 100
- Efficient chunk loading
- FPS cap option (30 FPS for battery saving)
```

### Load Times
```
Cold start:       < 5 seconds
World generation: < 3 seconds (first chunk)
Chunk loading:    < 0.1 second per chunk
```

---

## DEVELOPMENT PHASES

### Phase 1: Technical Foundation (4-6 tygodni)
```
Week 1-2:
□ Unity project setup (URP, Android)
□ Basic chunk system (single chunk)
□ Block placing/breaking
□ Simple player controller

Week 3-4:
□ Multi-chunk system
□ Chunk loading/unloading
□ Simple terrain generation (flat)
□ Basic camera controls

Week 5-6:
□ Mobile touch controls
□ Basic UI (hotbar, inventory)
□ 10 podstawowych bloków
□ Test build na urządzeniu Android
```

### Phase 2: Gameplay Core (6-8 tygodni)
```
Week 7-10:
□ Perlin noise terrain generation
□ 5 biomów
□ 25+ typów bloków
□ Jaskinie
□ Day/night cycle

Week 11-14:
□ Crafting system
□ Tools & weapons (5 tiers)
□ Inventory management
□ Creative vs Survival mode
□ Health & hunger system
```

### Phase 3: Graphics & Polish (6-8 tygodni)
```
Week 15-18:
□ High-quality tekstury
□ Lighting system (smooth lighting)
□ Water shader
□ Particle effects
□ Shadows

Week 19-22:
□ Audio (SFX + music)
□ UI/UX polish
□ Animations (player, blocks)
□ Tutorial/Help screen
□ Settings menu
```

### Phase 4: Optimization & Testing (4-6 tygodni)
```
Week 23-26:
□ Performance profiling
□ Greedy meshing optimization
□ Memory optimization
□ Battery usage optimization
□ Bug fixing

Week 27-28:
□ Beta testing (real devices)
□ Crash analytics integration
□ Final adjustments
□ Prepare for release
```

**Total: 20-28 tygodni (5-7 miesięcy)**

---

## TESTING STRATEGY

### Unit Testing
```
- Block placement logic
- Chunk generation
- Inventory management
- Crafting recipes
```

### Device Testing
```
Must test on:
- Minimum spec device (Android 7, 2GB RAM)
- Mid-range device (Android 10, 4GB RAM)
- High-end device (Android 13, 8GB+ RAM)
- Different screen sizes (5", 6.5", tablets)
```

### Performance Testing
```
Scenarios:
- 100+ active chunks
- Rapid block placing/breaking
- Long gameplay sessions (1+ hour)
- Memory leak detection
- Battery drain measurement
```

### User Testing
```
Focus areas:
- Control intuitiveness
- Tutorial clarity
- Feature discoverability
- Performance on target devices
```

---

## POTENTIAL ISSUES & SOLUTIONS

### Issue 1: Rendering Performance
```
Problem: Zbyt niski FPS na słabszych urządzeniach
Solutions:
✓ Greedy meshing (reduce triangles by 80-90%)
✓ Frustum culling (nie renderuj poza ekranem)
✓ Aggressive chunk unloading
✓ LOD system dla odległych chunków
✓ Quality settings (Low/Med/High)
```

### Issue 2: Memory Usage
```
Problem: Out of memory crashes
Solutions:
✓ Chunk unloading (distance-based)
✓ Texture atlasing (reduce texture count)
✓ Mesh compression
✓ Object pooling (nie twórz nowych obiektów)
✓ GC optimization (avoid allocations w Update())
```

### Issue 3: Touch Controls
```
Problem: Trudne sterowanie na małych ekranach
Solutions:
✓ Customizable UI layout
✓ Button size adjustment
✓ Touch sensitivity settings
✓ Auto-aim assist (subtle)
✓ Gyroscope camera option
```

### Issue 4: World Generation Speed
```
Problem: Lag podczas generowania chunków
Solutions:
✓ Async chunk generation (background thread)
✓ Generation queue z priority
✓ Pre-generate chunks ahead gracza
✓ Cache generated chunks
```

### Issue 5: Battery Drain
```
Problem: Szybkie rozładowanie baterii
Solutions:
✓ FPS limiter (30 FPS option)
✓ Reduce draw distance option
✓ Lower quality graphics option
✓ Sleep mode when paused
✓ Optimize physics calculations
```

---

## MONETIZATION (Optional)

### Recommended Model: Freemium
```
Free:
✓ Pełna gra (core gameplay)
✓ Unlimited worlds
✓ All blocks & items

Premium ($2.99 one-time):
✓ Remove ads
✓ Exclusive skins pack
✓ Cloud save support
✓ Support developer

In-App Purchases:
- Skin packs ($0.99 - $1.99)
- Texture packs ($1.99)
- World templates ($0.99)
```

### Alternative: Premium ($4.99)
```
✓ Paid download
✓ No ads
✓ All features unlocked
✓ Free future updates
```

---

## LEGAL CONSIDERATIONS

### Copyright
```
CRITICAL:
✗ NIE kopiuj bezpośrednio z Minecraft
✗ NIE używaj ich tekstur, modeli, dźwięków
✗ NIE używaj ich nazw (Creeper, Enderman, etc.)

✓ Inspiruj się mechanikami (legal)
✓ Własny art style (nawet jeśli podobny)
✓ Własne nazwy
✓ Własny content
```

### Privacy Policy
```
Required for Google Play:
- Zbierane dane (jeśli jakieś)
- Użycie ads (jeśli są)
- Analytics (jeśli używane)
- Third-party services
```

### Age Rating
```
Recommended: PEGI 7 / ESRB E
- Mild fantasy violence (opcjonalnie)
- No inappropriate content
```

---

## PUBLISHING CHECKLIST

### Pre-Launch
```
□ Comprehensive testing (min 3 devices)
□ Crash-free rate > 99%
□ Performance targets met
□ Privacy Policy created
□ Store assets (icon, screenshots, video)
□ App description (PL + EN)
□ Google Play Developer account ($25)
```

### Store Listing
```
Required:
- App name: Boxtox-Craft
- Short description (80 chars)
- Full description (4000 chars)
- Icon (512x512)
- Feature graphic (1024x500)
- Screenshots (min 2, landscape)
- Optional: Promo video (YouTube)
```

### Post-Launch
```
□ Monitor analytics (crashes, retention)
□ Respond to reviews (24-48h)
□ Bug fix updates (priority)
□ Feature updates (monthly)
□ Community engagement (Discord/social)
```

---

## SUCCESS METRICS

### Technical KPIs
```
✓ Crash-free rate: > 99%
✓ Average FPS: > 30
✓ App size: < 150 MB
✓ Load time: < 5 seconds
✓ 1-day retention: > 40%
✓ 7-day retention: > 20%
```

### User Satisfaction
```
✓ Average rating: > 4.0 stars
✓ Positive reviews: > 70%
✓ Tutorial completion: > 80%
✓ Average session: > 10 minutes
```

---

## HELPFUL RESOURCES

### Unity Learning
```
- Unity Learn: Mobile Game Development
- Brackeys YouTube: Minecraft tutorials
- Sebastian Lague: Procedural generation
- Catlike Coding: Hex Map series (voxel)
```

### Asset Creation
```
- Blender (3D modeling): FREE
- Aseprite (pixel art): $19.99
- GIMP (textures): FREE
- Audacity (audio): FREE
```

### Libraries & Tools
```
- Unity ProBuilder (in-engine modeling)
- DOTween (animations)
- TextMesh Pro (UI text)
- Unity Analytics
- Firebase (optional: cloud, analytics)
```

---

## CONTACT & ITERATION

### For AI Assistant (Claude Opus):

**Ty jesteś ekspertem pomagającym w realizacji tego projektu.**

Kiedy użytkownik prosi o pomoc, powinieneś:

1. ✅ **Rozumieć kontekst** - odnosić się do tego dokumentu
2. ✅ **Dawać konkretny kod** - działające przykłady w C#/Unity
3. ✅ **Wyjaśniać decyzje** - dlaczego X zamiast Y
4. ✅ **Sugerować best practices** - optymalizacje, architektura
5. ✅ **Debugować problemy** - analizować błędy i proponować rozwiązania

**Przykładowe zapytania użytkownika:**
- "Jak zaimplementować chunk loading system?"
- "Potrzebuję kodu do greedy meshing"
- "Jak zoptymalizować rendering bloków?"
- "Pomóż mi z touch controls na mobile"
- "Jak zapisać world do pliku?"

**Twoja odpowiedź powinna zawierać:**
1. Krótkie wyjaśnienie konceptu
2. Pełny, działający kod
3. Komentarze w kodzie
4. Dodatkowe uwagi o optymalizacji/edge cases

---

## QUICK START GUIDE

### Dla AI: Pierwsze kroki z użytkownikiem

Jeśli użytkownik pyta "od czego zacząć?":

```
1. Setup Environment:
   □ Zainstaluj Unity Hub + Unity 2022 LTS
   □ Dodaj Android Build Support
   □ Utwórz nowy projekt 3D (URP template)

2. Create Basic Structure:
   □ Folders: Scripts/, Prefabs/, Materials/, Textures/
   □ Empty GameObjects: GameManager, WorldGenerator, Player

3. First Prototype (1 chunk):
   □ Chunk.cs - array 16x16x16
   □ Block.cs - struct z BlockType
   □ ChunkRenderer.cs - generate mesh
   □ Test na urządzeniu

4. Iterate:
   □ Multi-chunk system
   □ Player movement
   □ Block interaction
   □ Touch controls
```

---

## PODSUMOWANIE DLA AI

**Projekt Boxtox-Craft** to ambitna, ale wykonalna gra voxelowa mobilna.

**Twoja rola:**
- Doradca techniczny
- Code generator
- Problem solver
- Optimizer

**Kluczowe priorytety:**
1. 🎯 Wydajność (mobile-first)
2. 🎮 Intuicyjne kontrolki
3. 🎨 Przyjemna grafika
4. 🔧 Clean, maintainable code
5. 📈 Skalowalna architektura

**Pamiętaj:**
- Mobile = limited resources
- Unity C# best practices
- Async dla heavy operations
- Object pooling
- Profiling tools (Unity Profiler)

**Jesteś gotowy pomóc! 🚀**

---

*Dokument wersja 1.0 - Stworzony dla projektu Boxtox-Craft*
*Ostatnia aktualizacja: 2025-01-15*
