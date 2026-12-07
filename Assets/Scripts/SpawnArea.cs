using UnityEngine;

public class SpawnArea : MonoBehaviour
{
    [SerializeField] Vector2 Size;
    [SerializeField] AttackingEnemy[] Enemys;
    [SerializeField] int MaxEnemies;
    [SerializeField] float SpawnTime;
    [SerializeField] float DeSpawnRadius = 30;

    public int enemyCount;

    PlayerOverworld player;

    private void Start()
    {
        player = FindAnyObjectByType<PlayerOverworld>();
        InvokeRepeating("Spawn", SpawnTime, SpawnTime);
    }

    void Spawn()
    {
        if(enemyCount >= MaxEnemies) { return; }
        Vector3 SpawnPos = new Vector3(Random.Range(-Size.x, Size.x), Random.Range(-Size.y, Size.y)) / 2;
        if(Vector2.Distance(SpawnPos + transform.position, player.transform.position) < Camera.main.orthographicSize * Camera.main.aspect || Vector2.Distance(SpawnPos + transform.position, player.transform.position) > DeSpawnRadius) { return; }
        AttackingEnemy enemy = Instantiate(Enemys[Random.Range(0, Enemys.Length)], transform.position + SpawnPos, Quaternion.identity);
        enemy.spawnArea = this;
        enemyCount++;
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(transform.position, Size);
    }
}
