
using UnityEngine;
using System.Collections.Generic;

public class TrashSpawner : MonoBehaviour
{
    public GameObject[] trashPrefabs;

    public float spawnInterval = 1.0f;
    public int maxTrash = 25;

    private float timer = 0f;
    private List<GameObject> activeTrash = new List<GameObject>();

    void Update()
    {
        activeTrash.RemoveAll(item => item == null);

        timer += Time.deltaTime;

        if (timer >= spawnInterval && activeTrash.Count < maxTrash)
        {
            SpawnTrash();
            timer = 0f;
        }
    }

    void SpawnTrash()
    {
        if (trashPrefabs.Length == 0) return;

        int randomIndex = Random.Range(0, trashPrefabs.Length);

        float x = Random.Range(0.1f, 0.9f);
        float y = Random.Range(0.2f, 0.8f);

        Camera cam = Camera.main;

        Vector3 position = cam.ViewportToWorldPoint(
            new Vector3(x, y, -cam.transform.position.z)
        );

        position.z = 0;

        GameObject newTrash = Instantiate(
            trashPrefabs[randomIndex],
            position,
            Quaternion.identity
        );

        activeTrash.Add(newTrash);
    }
}
