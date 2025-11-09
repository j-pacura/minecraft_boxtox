# 🎮 Boxtox-Craft

Mobilna gra voxelowa w stylu Minecraft na platformę Android.

## 📋 Wymagania

### Unity Setup
- **Unity Version**: 2022 LTS lub nowszy
- **Render Pipeline**: Universal Render Pipeline (URP)
- **Platform**: Android Build Support

### Specyfikacja Docelowa
- Android API 24+ (Android 7.0+)
- RAM: 2-8 GB
- Target FPS: 30-60

## 🚀 Quick Start

### 1. Instalacja Unity

```bash
# Pobierz Unity Hub z:
# https://unity.com/download

# Zainstaluj Unity 2022 LTS z modułami:
# - Android Build Support
# - Android SDK & NDK Tools
# - OpenJDK
```

### 2. Setup Projektu

1. Otwórz Unity Hub
2. Kliknij "Add" → "Add project from disk"
3. Wybierz folder `minecraft_boxtox`
4. Otwórz projekt

### 3. Konfiguracja URP

Jeśli projekt nie ma URP:
1. Window → Package Manager
2. Zainstaluj "Universal RP"
3. Edit → Project Settings → Graphics
4. Ustaw URP Asset jako Scriptable Render Pipeline Asset

### 4. Konfiguracja Android

1. File → Build Settings
2. Wybierz Android → Switch Platform
3. Player Settings:
   - Minimum API Level: Android 7.0 (API 24)
   - Target API Level: Automatic (highest installed)
   - Scripting Backend: IL2CPP
   - Target Architectures: ARM64

## 📁 Struktura Projektu

```
Assets/
├── Scripts/
│   ├── Core/           # GameManager, podstawowe systemy
│   ├── World/          # Chunk, WorldGenerator, BlockDatabase
│   ├── Player/         # PlayerController, Inventory
│   ├── UI/             # Menu, HUD, InventoryUI
│   └── Utils/          # Helper classes, extensions
├── Prefabs/            # Prefabrykaty (Player, Chunks, UI)
├── Materials/          # Materiały (Block, Water, Sky)
├── Textures/           # Tekstury bloków, UI
└── Audio/
    ├── SFX/           # Efekty dźwiękowe
    └── Music/         # Muzyka tła
```

## 🎯 Core Systems

### 1. Chunk System
- Rozmiar: 16x16x256 bloków
- Greedy meshing dla optymalizacji
- Async generation
- Distance-based loading/unloading

### 2. World Generation
- Perlin/Simplex noise
- 5+ biomów
- Proceduralne jaskinie
- Nieskończony świat

### 3. Player
- FPP controller
- Mobile touch controls
- Block interaction (mining, placing)
- Inventory system

### 4. Rendering
- Frustum culling
- Occlusion culling
- Texture atlasing
- Mobile-optimized shaders

## 🎮 Controls (Mobile)

- **Left Joystick**: Ruch gracza
- **Right Drag**: Obrót kamery
- **Bottom-Right Button**: Skok
- **Long Press**: Kopanie bloku
- **Tap**: Stawianie bloku

## 📊 Performance Targets

| Metric | Target |
|--------|--------|
| FPS (High-end) | 60 |
| FPS (Mid-range) | 45 |
| FPS (Low-end) | 30 |
| RAM Usage | < 1 GB |
| APK Size | < 150 MB |
| Load Time | < 5s |

## 🔧 Development Phases

### Phase 1: Foundation (Current) ✅
- [x] Struktura projektu
- [ ] Basic chunk system
- [ ] Block placing/breaking
- [ ] Simple player controller

### Phase 2: Gameplay Core
- [ ] Terrain generation (Perlin noise)
- [ ] 5 biomów
- [ ] 25+ bloków
- [ ] Day/night cycle

### Phase 3: Graphics & Polish
- [ ] Advanced textures
- [ ] Lighting system
- [ ] Water shader
- [ ] Particle effects

### Phase 4: Optimization
- [ ] Performance profiling
- [ ] Memory optimization
- [ ] Battery optimization
- [ ] Bug fixing

## 🛠️ Scripts Overview

### Core Scripts

**GameManager.cs** - Singleton zarządzający całą grą
- Inicjalizacja systemów
- State management
- Save/Load

**Block.cs** - Struktura pojedynczego bloku
```csharp
public struct Block
{
    public BlockType type;
    public byte lightLevel;
}
```

**Chunk.cs** - Reprezentacja chunka 16x16x256
- Block array
- Mesh generation
- Serialization

**ChunkManager.cs** - Zarządza wszystkimi chunkami
- Loading/unloading
- Generation queue
- Neighbor references

**WorldGenerator.cs** - Proceduralna generacja świata
- Perlin noise terrain
- Biome selection
- Cave generation

**PlayerController.cs** - Kontrola gracza
- Mobile touch input
- Movement & physics
- Block interaction

## 📚 Dokumentacja

Szczegółowa dokumentacja projektu: `Boxtox-Craft_AI_Brief.md`

## 🐛 Testing

### Unit Tests
```bash
# W Unity:
Window → General → Test Runner
```

### Device Testing
1. Build APK (File → Build Settings → Build)
2. Zainstaluj na urządzeniu Android
3. Testuj performance z Unity Profiler

## 📄 Licencja

Projekt własny - inspirowany mechanikami Minecraft, ale z unikalną implementacją.

⚠️ **Nie używamy żadnych assets z Minecraft** - wszystkie tekstury, modele i kod są własne.

## 👨‍💻 Rozwój

Projekt rozwijany z pomocą Claude Opus 4.1

---

**Status**: 🚧 W trakcie rozwoju - Phase 1
**Ostatnia aktualizacja**: 2025-11-09
