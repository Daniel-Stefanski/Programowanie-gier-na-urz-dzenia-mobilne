
using System.Collections.Generic;
using UnityEngine;

public class CampusGenerator : MonoBehaviour
{
    [Header("Gracz")]
    [SerializeField] private Transform player;

    [Header("Prefaby zasobow")]
    [SerializeField] private Collectible notesPrefab;
    [SerializeField] private Collectible flashcardsPrefab;
    [SerializeField] private Collectible pendrivePrefab;

    [Header("Liczby zasobow")]
    [SerializeField] private int notesCount = 10;
    [SerializeField] private int flashcardsCount = 6;
    [SerializeField] private int pendriveCount = 2;

    [Header("Losowe przeszkody")]
    [SerializeField] private GameObject[] obstaclePrefabs;
    [SerializeField] private int obstacleCount = 8;

    [Header("Zagrozenia")]
    [SerializeField] private GameObject[] hazardPrefabs;
    [SerializeField] private int hazardCount = 4;

    [Header("Obszar losowania - komorki mapy")]
    [SerializeField]
    private Vector2Int minCell = new Vector2Int(-22, -16);

    [SerializeField]
    private Vector2Int maxCell = new Vector2Int(21, 15);

    [Header("Kolizje")]
    [SerializeField] private LayerMask blockerMask;

    [Header("Organizacja")]
    [SerializeField] private Transform generatedParent;

    private readonly List<Vector2> usedPositions =
        new List<Vector2>();

    private static readonly Vector2Int[] directions =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    private void Start()
    {
        if (player == null ||
            notesPrefab == null ||
            flashcardsPrefab == null ||
            pendrivePrefab == null)
        {
            Debug.LogError(
                "CampusGenerator: brak gracza lub prefabow zasobow."
            );
            return;
        }

        SpawnObstacles();

        Physics2D.SyncTransforms();

        List<Vector2Int> reachable = FindReachableCells();

        Shuffle(reachable);

        int cursor = 0;
        int spawnedResources = 0;

        spawnedResources += SpawnResources(
            notesPrefab,
            notesCount,
            reachable,
            ref cursor
        );

        spawnedResources += SpawnResources(
            flashcardsPrefab,
            flashcardsCount,
            reachable,
            ref cursor
        );

        spawnedResources += SpawnResources(
            pendrivePrefab,
            pendriveCount,
            reachable,
            ref cursor
        );

        if (GameManager.Instance != null)
        {
            GameManager.Instance.ConfigureTotalResources(
                spawnedResources
            );
        }

        SpawnHazards(reachable, ref cursor);

        int expected =
            notesCount + flashcardsCount + pendriveCount;

        if (spawnedResources != expected)
        {
            Debug.LogWarning(
                "Generator: nie udalo sie rozmiescic " +
                "wszystkich zasobow. Sprawdz dostepna mape."
            );
        }

        Debug.Log(
            "Wygenerowano zasobow: " + spawnedResources
        );
    }

    private Vector2 CellCenter(Vector2Int cell)
    {
        return new Vector2(
            cell.x + 0.5f,
            cell.y + 0.5f
        );
    }

    private bool InsideMap(Vector2Int cell)
    {
        return cell.x >= minCell.x &&
               cell.x <= maxCell.x &&
               cell.y >= minCell.y &&
               cell.y <= maxCell.y;
    }

    private bool CanStand(Vector2Int cell)
    {
        if (!InsideMap(cell))
            return false;

        return Physics2D.OverlapCircle(
            CellCenter(cell),
            0.34f,
            blockerMask
        ) == null;
    }

    private void SpawnObstacles()
    {
        if (obstaclePrefabs == null ||
            obstaclePrefabs.Length == 0)
            return;

        int created = 0;

        for (int attempt = 0;
             attempt < 300 && created < obstacleCount;
             attempt++)
        {
            Vector2Int cell = new Vector2Int(
                Random.Range(minCell.x, maxCell.x + 1),
                Random.Range(minCell.y, maxCell.y + 1)
            );

            Vector2 position = CellCenter(cell);

            // Zachowujemy glowne alejki drozne.
            if (Mathf.Abs(position.x) < 2.5f ||
                Mathf.Abs(position.y) < 2.5f)
                continue;

            if (Vector2.Distance(
                position, player.position) < 4f)
                continue;

            if (Physics2D.OverlapCircle(
                position, 1.1f, blockerMask) != null)
                continue;

            if (IsNearUsed(position, 2f))
                continue;

            GameObject prefab = obstaclePrefabs[
                Random.Range(0, obstaclePrefabs.Length)
            ];

            if (prefab == null)
                continue;

            Instantiate(
                prefab,
                position,
                Quaternion.identity,
                generatedParent
            );

            usedPositions.Add(position);
            created++;

            Physics2D.SyncTransforms();
        }

        Debug.Log(
            "Wylosowano przeszkod: " + created
        );
    }

    private List<Vector2Int> FindReachableCells()
    {
        List<Vector2Int> result =
            new List<Vector2Int>();

        Vector2Int start = new Vector2Int(
            Mathf.FloorToInt(player.position.x),
            Mathf.FloorToInt(player.position.y)
        );

        if (!CanStand(start))
        {
            Debug.LogError(
                "Gracz stoi na niedostepnym polu."
            );
            return result;
        }

        Queue<Vector2Int> queue =
            new Queue<Vector2Int>();

        HashSet<Vector2Int> visited =
            new HashSet<Vector2Int>();

        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            Vector2Int current = queue.Dequeue();
            result.Add(current);

            foreach (Vector2Int direction in directions)
            {
                Vector2Int next = current + direction;

                if (visited.Contains(next) ||
                    !CanStand(next))
                    continue;

                // Sprawdzamy rowniez przejscie
                // pomiedzy srodkami pol.
                RaycastHit2D hit = Physics2D.CircleCast(
                    CellCenter(current),
                    0.30f,
                    new Vector2(direction.x, direction.y),
                    1f,
                    blockerMask
                );

                if (hit.collider != null)
                    continue;

                visited.Add(next);
                queue.Enqueue(next);
            }
        }

        return result;
    }

    private int SpawnResources(
        Collectible prefab,
        int amount,
        List<Vector2Int> cells,
        ref int cursor)
    {
        int created = 0;

        while (created < amount &&
               TryGetPosition(
                   cells, ref cursor, out Vector2 position))
        {
            Instantiate(
                prefab,
                position,
                Quaternion.identity,
                generatedParent
            );

            created++;
        }

        return created;
    }

    private void SpawnHazards(
        List<Vector2Int> cells,
        ref int cursor)
    {
        if (hazardPrefabs == null ||
            hazardPrefabs.Length == 0)
            return;

        int created = 0;

        while (created < hazardCount &&
               TryGetPosition(
                   cells, ref cursor, out Vector2 position))
        {
            GameObject prefab = hazardPrefabs[
                Random.Range(0, hazardPrefabs.Length)
            ];

            if (prefab == null)
                continue;

            Instantiate(
                prefab,
                position,
                Quaternion.identity,
                generatedParent
            );

            created++;
        }
    }

    private bool TryGetPosition(
        List<Vector2Int> cells,
        ref int cursor,
        out Vector2 position)
    {
        while (cursor < cells.Count)
        {
            Vector2 candidate = CellCenter(cells[cursor]);
            cursor++;

            if (Vector2.Distance(
                candidate, player.position) < 2f)
                continue;

            if (IsNearUsed(candidate, 1.3f))
                continue;

            position = candidate;
            usedPositions.Add(position);
            return true;
        }

        position = Vector2.zero;
        return false;
    }

    private bool IsNearUsed(Vector2 position, float distance)
    {
        foreach (Vector2 used in usedPositions)
        {
            if (Vector2.Distance(used, position) < distance)
                return true;
        }

        return false;
    }

    private void Shuffle(List<Vector2Int> cells)
    {
        for (int i = cells.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);

            Vector2Int temporary = cells[i];
            cells[i] = cells[j];
            cells[j] = temporary;
        }
    }
}