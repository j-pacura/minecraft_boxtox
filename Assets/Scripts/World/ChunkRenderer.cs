using UnityEngine;
using System.Collections.Generic;
using BoxtoxCraft.Core;

namespace BoxtoxCraft.World
{
    /// <summary>
    /// Generuje mesh dla chunka używając Greedy Meshing algorytmu.
    /// Greedy Meshing łączy sąsiadujące identyczne faces w większe quady,
    /// redukując liczbę trójkątów nawet o 80-90%.
    /// </summary>
    public class ChunkRenderer : MonoBehaviour
    {
        // Kierunki dla 6 stron bloku
        private static readonly Vector3Int[] directions = new Vector3Int[]
        {
            Vector3Int.up,      // Top
            Vector3Int.down,    // Bottom
            Vector3Int.forward, // North
            Vector3Int.back,    // South
            Vector3Int.right,   // East
            Vector3Int.left     // West
        };

        // Normalne dla każdej strony
        private static readonly Vector3[] normals = new Vector3[]
        {
            Vector3.up,
            Vector3.down,
            Vector3.forward,
            Vector3.back,
            Vector3.right,
            Vector3.left
        };

        // UV coordinates (0-1)
        private static readonly Vector2[] uvs = new Vector2[]
        {
            new Vector2(0, 0),
            new Vector2(0, 1),
            new Vector2(1, 1),
            new Vector2(1, 0)
        };

        /// <summary>
        /// Generuje mesh dla danego chunka
        /// </summary>
        public static Mesh GenerateMesh(Chunk chunk)
        {
            List<Vector3> vertices = new List<Vector3>();
            List<int> triangles = new List<int>();
            List<Vector2> uvCoords = new List<Vector2>();
            List<Vector3> meshNormals = new List<Vector3>();

            // Dla każdej strony (6 kierunków)
            for (int dir = 0; dir < 6; dir++)
            {
                Vector3Int direction = directions[dir];
                Vector3 normal = normals[dir];

                // Greedy Meshing dla tej strony
                GreedyMeshFace(chunk, dir, direction, normal, vertices, triangles, uvCoords, meshNormals);
            }

            // Stwórz mesh
            Mesh mesh = new Mesh();
            mesh.name = $"Chunk_{chunk.coord.x}_{chunk.coord.z}";
            mesh.vertices = vertices.ToArray();
            mesh.triangles = triangles.ToArray();
            mesh.uv = uvCoords.ToArray();
            mesh.normals = meshNormals.ToArray();

            // Optymalizacja
            mesh.Optimize();
            mesh.RecalculateBounds();

            return mesh;
        }

        /// <summary>
        /// Greedy Meshing dla jednej strony chunka
        /// </summary>
        private static void GreedyMeshFace(
            Chunk chunk,
            int faceDir,
            Vector3Int direction,
            Vector3 normal,
            List<Vector3> vertices,
            List<int> triangles,
            List<Vector2> uvCoords,
            List<Vector3> normals)
        {
            // Określ wymiary plane'u do skanowania
            int width = Chunk.CHUNK_WIDTH;
            int height = Chunk.CHUNK_HEIGHT;
            int depth = Chunk.CHUNK_DEPTH;

            // Mask do zaznaczania które faces są widoczne
            BlockType[,] mask = new BlockType[width, height];

            // Iteruj przez każdą "slice" chunka w kierunku normalnej
            for (int d = 0; d < depth; d++)
            {
                // Resetuj maskę
                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        mask[i, j] = BlockType.Air;
                    }
                }

                // Wypełnij maskę dla tego slice'a
                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; j++)
                    {
                        Vector3Int blockPos = GetBlockPosition(faceDir, i, j, d);

                        // Sprawdź czy pozycja jest w chunku
                        if (!chunk.IsValidPosition(blockPos.x, blockPos.y, blockPos.z))
                            continue;

                        BlockType blockType = chunk.GetBlockType(blockPos.x, blockPos.y, blockPos.z);

                        // Skip jeśli blok jest air
                        if (blockType == BlockType.Air)
                            continue;

                        // Sprawdź czy face jest widoczny (sąsiad jest transparent)
                        Vector3Int neighborPos = blockPos + direction;

                        if (IsFaceVisible(chunk, neighborPos))
                        {
                            mask[i, j] = blockType;
                        }
                    }
                }

                // Greedy meshing na masce
                for (int i = 0; i < width; i++)
                {
                    for (int j = 0; j < height; )
                    {
                        if (mask[i, j] != BlockType.Air)
                        {
                            BlockType currentType = mask[i, j];

                            // Rozszerz w górę (height)
                            int h = 1;
                            while (j + h < height && mask[i, j + h] == currentType)
                            {
                                h++;
                            }

                            // Rozszerz w bok (width)
                            int w = 1;
                            bool done = false;
                            while (i + w < width && !done)
                            {
                                // Sprawdź kolumnę
                                for (int k = 0; k < h; k++)
                                {
                                    if (mask[i + w, j + k] != currentType)
                                    {
                                        done = true;
                                        break;
                                    }
                                }

                                if (!done)
                                    w++;
                            }

                            // Dodaj quad do mesha
                            AddQuad(
                                faceDir,
                                i, j, d,
                                w, h,
                                direction, normal,
                                vertices, triangles, uvCoords, normals
                            );

                            // Wyczyść maskę dla tego obszaru
                            for (int x = 0; x < w; x++)
                            {
                                for (int y = 0; y < h; y++)
                                {
                                    mask[i + x, j + y] = BlockType.Air;
                                }
                            }

                            j += h;
                        }
                        else
                        {
                            j++;
                        }
                    }
                }
            }
        }

        /// <summary>
        /// Dodaje quad (2 trójkąty) do mesha
        /// </summary>
        private static void AddQuad(
            int faceDir,
            int x, int y, int z,
            int width, int height,
            Vector3Int direction,
            Vector3 normal,
            List<Vector3> vertices,
            List<int> triangles,
            List<Vector2> uvCoords,
            List<Vector3> normals)
        {
            int vertexIndex = vertices.Count;

            // Oblicz 4 wierzchołki quad'a
            Vector3 v1, v2, v3, v4;

            switch (faceDir)
            {
                case 0: // Top
                    v1 = new Vector3(x, y + 1, z);
                    v2 = new Vector3(x, y + 1, z + height);
                    v3 = new Vector3(x + width, y + 1, z + height);
                    v4 = new Vector3(x + width, y + 1, z);
                    break;

                case 1: // Bottom
                    v1 = new Vector3(x, y, z);
                    v2 = new Vector3(x + width, y, z);
                    v3 = new Vector3(x + width, y, z + height);
                    v4 = new Vector3(x, y, z + height);
                    break;

                case 2: // North (Forward)
                    v1 = new Vector3(x, y, z + 1);
                    v2 = new Vector3(x + width, y, z + 1);
                    v3 = new Vector3(x + width, y + height, z + 1);
                    v4 = new Vector3(x, y + height, z + 1);
                    break;

                case 3: // South (Back)
                    v1 = new Vector3(x, y, z);
                    v2 = new Vector3(x, y + height, z);
                    v3 = new Vector3(x + width, y + height, z);
                    v4 = new Vector3(x + width, y, z);
                    break;

                case 4: // East (Right)
                    v1 = new Vector3(x + 1, y, z);
                    v2 = new Vector3(x + 1, y + height, z);
                    v3 = new Vector3(x + 1, y + height, z + width);
                    v4 = new Vector3(x + 1, y, z + width);
                    break;

                case 5: // West (Left)
                    v1 = new Vector3(x, y, z);
                    v2 = new Vector3(x, y, z + width);
                    v3 = new Vector3(x, y + height, z + width);
                    v4 = new Vector3(x, y + height, z);
                    break;

                default:
                    v1 = v2 = v3 = v4 = Vector3.zero;
                    break;
            }

            // Dodaj wierzchołki
            vertices.Add(v1);
            vertices.Add(v2);
            vertices.Add(v3);
            vertices.Add(v4);

            // Dodaj trójkąty (2 triangles = 6 indices)
            triangles.Add(vertexIndex);
            triangles.Add(vertexIndex + 1);
            triangles.Add(vertexIndex + 2);

            triangles.Add(vertexIndex);
            triangles.Add(vertexIndex + 2);
            triangles.Add(vertexIndex + 3);

            // Dodaj UV (scaled by quad size)
            uvCoords.Add(new Vector2(0, 0));
            uvCoords.Add(new Vector2(width, 0));
            uvCoords.Add(new Vector2(width, height));
            uvCoords.Add(new Vector2(0, height));

            // Dodaj normalne
            for (int i = 0; i < 4; i++)
            {
                normals.Add(normal);
            }
        }

        /// <summary>
        /// Sprawdza czy face jest widoczny (czy sąsiad jest transparent)
        /// </summary>
        private static bool IsFaceVisible(Chunk chunk, Vector3Int pos)
        {
            // Jeśli poza chunkiem - assume visible (może być obsłużone przez sąsiada)
            if (!chunk.IsValidPosition(pos.x, pos.y, pos.z))
            {
                // Górna granica = zawsze widoczna
                if (pos.y >= Chunk.CHUNK_HEIGHT)
                    return true;

                // Dolna granica = zawsze niewidoczna
                if (pos.y < 0)
                    return false;

                // Boki - TODO: check sąsiednich chunków
                return true;
            }

            // Jeśli sąsiad jest Air lub transparent - face jest widoczny
            BlockType neighborType = chunk.GetBlockType(pos.x, pos.y, pos.z);
            return neighborType == BlockType.Air || BlockDatabase.Instance.IsTransparent(neighborType);
        }

        /// <summary>
        /// Konwertuje współrzędne 2D maski na 3D pozycję bloku
        /// </summary>
        private static Vector3Int GetBlockPosition(int faceDir, int i, int j, int d)
        {
            switch (faceDir)
            {
                case 0: // Top
                case 1: // Bottom
                    return new Vector3Int(i, d, j);

                case 2: // North
                case 3: // South
                    return new Vector3Int(i, j, d);

                case 4: // East
                case 5: // West
                    return new Vector3Int(d, j, i);

                default:
                    return Vector3Int.zero;
            }
        }
    }
}
