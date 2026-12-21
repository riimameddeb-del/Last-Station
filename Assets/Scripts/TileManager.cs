using UnityEngine;
using System.Collections.Generic;

// Fait recommencer le décor (Tile_Gare) à l'infini devant Amy
// et supprime les copies qu'elle a déjà dépassées.
// La longueur est calculée automatiquement à partir des rails de Tile_Gare.
public class TileManager : MonoBehaviour
{
    [Header("Décor")]
    public GameObject tilePrefab;   // le prefab Tile_Gare (dans Assets/Prefabs)
    public Transform firstTile;     // le Tile_Gare déjà placé dans la scène

    [Header("Mesure automatique")]
    public string railName = "track";   // les objets dont le nom contient ce mot servent à mesurer
    public float lengthAdjust = 0f;     // petite correction si trou (+) ou chevauchement (-) entre deux copies

    [Header("Joueur")]
    public Transform player;        // Amy

    [Header("Réglages")]
    public float viewAhead = 200f;      // distance devant Amy où le décor doit déjà exister
    public float destroyBehind = 40f;   // distance derrière Amy avant de supprimer une copie

    struct Tile { public GameObject obj; public int index; }

    readonly List<Tile> tiles = new List<Tile>();
    float startZ, length;
    int nextIndex = 1;

    // Position, rotation et taille du premier décor, gardées en mémoire
    // (le premier Tile_Gare est supprimé quand Amy l'a dépassé)
    Vector3 basePos, baseScale;
    Quaternion baseRot;

    void Start()
    {
        if (!MeasureTile(out startZ, out float endZ))
        {
            Debug.LogError("TileManager : impossible de mesurer Tile_Gare.");
            enabled = false;
            return;
        }

        length = (endZ - startZ) + lengthAdjust;

        basePos = firstTile.position;
        baseRot = firstTile.rotation;
        baseScale = firstTile.localScale;
        Debug.Log("TileManager : longueur du décor = " + length.ToString("F2") + " m");

        tiles.Add(new Tile { obj = firstTile.gameObject, index = 0 });
    }

    // Mesure le début et la fin (en Z) des rails de Tile_Gare.
    // Si aucun rail n'est trouvé, mesure tout le décor.
    bool MeasureTile(out float minZ, out float maxZ)
    {
        minZ = float.MaxValue;
        maxZ = float.MinValue;
        bool found = false;

        Renderer[] all = firstTile.GetComponentsInChildren<Renderer>();
        string key = railName.ToLower();

        foreach (Renderer r in all)
        {
            if (string.IsNullOrEmpty(key) || !r.gameObject.name.ToLower().Contains(key)) continue;
            minZ = Mathf.Min(minZ, r.bounds.min.z);
            maxZ = Mathf.Max(maxZ, r.bounds.max.z);
            found = true;
        }

        if (!found)
        {
            foreach (Renderer r in all)
            {
                minZ = Mathf.Min(minZ, r.bounds.min.z);
                maxZ = Mathf.Max(maxZ, r.bounds.max.z);
                found = true;
            }
        }

        return found && maxZ - minZ > 1f;
    }

    void Update()
    {
        if (player == null) return;
        float z = player.position.z;

        // Créer les copies nécessaires devant Amy
        while (startZ + nextIndex * length < z + viewAhead)
            SpawnTile();

        // Supprimer les copies complètement dépassées
        while (tiles.Count > 1)
        {
            Tile oldest = tiles[0];
            float tileEnd = startZ + (oldest.index + 1) * length;
            if (tileEnd < z - destroyBehind)
            {
                Destroy(oldest.obj);
                tiles.RemoveAt(0);
            }
            else break;
        }
    }

    void SpawnTile()
    {
        Vector3 pos = basePos + Vector3.forward * (length * nextIndex);
        GameObject t = Instantiate(tilePrefab, pos, baseRot);
        t.transform.localScale = baseScale;
        tiles.Add(new Tile { obj = t, index = nextIndex });
        nextIndex++;
    }
}