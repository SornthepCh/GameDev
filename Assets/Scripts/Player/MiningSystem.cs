
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class MiningSystem : MonoBehaviour
{
    [Header("References")]
    public Tilemap wallTilemap;
    public Camera mainCamera;

    [Header("Block Tiles")]
    public TileBase dirtTile;
    public TileBase stoneTile;
    public TileBase sandTile;

    [Header("Mining Settings")]
    public float miningRange = 1.5f;
    public float miningPower = 10f;

    [Header("Block Health")]
    public float dirtHP = 20f;
    public float stoneHP = 60f;
    public float sandHP = 15f;
    public float defaultHP = 30f;

    [Header("Shake Settings")]
    public float shakeAmount = 0.1f;
    public float shakeInterval = 0.1f;

    private Dictionary<Vector3Int, float> blockHealth =
        new Dictionary<Vector3Int, float>();

    private Vector3Int currentCell;
    private Vector3Int shakenCell;

    private bool hasTarget = false;
    private bool hasShakenCell = false;

    private float shakeTimer = 0f;

    void Update()
    {
        if (Mouse.current == null || mainCamera == null)
        {
            StopShake();
            hasTarget = false;
            return;
        }

        if (!Mouse.current.leftButton.isPressed)
        {
            StopShake();
            hasTarget = false;
            return;
        }

        Vector2 mousePosition =
            Mouse.current.position.ReadValue();

        Vector3 screenPosition = new Vector3(
            mousePosition.x,
            mousePosition.y,
            -mainCamera.transform.position.z
        );

        Vector3 worldPosition =
            mainCamera.ScreenToWorldPoint(screenPosition);

        Vector3Int cell =
            wallTilemap.WorldToCell(worldPosition);

        TileBase tile = wallTilemap.GetTile(cell);

        if (tile == null)
        {
            StopShake();
            hasTarget = false;
            return;
        }

        Vector3 blockPosition =
            wallTilemap.GetCellCenterWorld(cell);

        float distance = Vector2.Distance(
            transform.position,
            blockPosition
        );

        if (distance > miningRange)
        {
            StopShake();
            hasTarget = false;
            return;
        }

        // เปลี่ยนเป้าหมาย
        if (!hasTarget || currentCell != cell)
        {
            StopShake();

            currentCell = cell;
            hasTarget = true;

            if (!blockHealth.ContainsKey(cell))
            {
                blockHealth[cell] = GetBlockHP(tile);
            }

            Debug.Log("เริ่มขุด: " + tile.name);
        }

        // ลด HP
        blockHealth[cell] -= miningPower * Time.deltaTime;

        // ทำให้บล็อกสั่น
        ShakeBlock(cell);

        // ตรวจสอบการทำลาย
        if (blockHealth[cell] <= 0)
        {
            StopShake();

            wallTilemap.SetTile(cell, null);

            blockHealth.Remove(cell);

            hasTarget = false;

            Debug.Log("บล็อกแตกแล้ว!");
        }
    }

    void ShakeBlock(Vector3Int cell)
    {
        if (!hasShakenCell || shakenCell != cell)
        {
            shakenCell = cell;
            hasShakenCell = true;
            shakeTimer = 0f;
        }

        shakeTimer += Time.deltaTime;

        if (shakeTimer >= shakeInterval)
        {
            shakeTimer = 0f;

            Vector2 offset =
                Random.insideUnitCircle * shakeAmount;

            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(offset.x, offset.y, 0),
                Quaternion.identity,
                Vector3.one
            );

            wallTilemap.SetTransformMatrix(cell, matrix);
        }
    }

    void StopShake()
    {
        if (hasShakenCell)
        {
            wallTilemap.SetTransformMatrix(
                shakenCell,
                Matrix4x4.identity
            );

            hasShakenCell = false;
        }
    }

    float GetBlockHP(TileBase tile)
    {
        if (tile == dirtTile)
            return dirtHP;

        if (tile == stoneTile)
            return stoneHP;

        if (tile == sandTile)
            return sandHP;

        return defaultHP;
    }

    void OnDisable()
    {
        StopShake();
    }
}
