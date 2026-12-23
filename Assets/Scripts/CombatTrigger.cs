using System.Collections.Generic;
using UnityEngine;

public class CombatTrigger : MonoBehaviour
{
    [SerializeField] List<EnemyData> enemies;

    public bool Remember, DontHurt;

    SceneLoader sceneLoader;

    private void Start()
    {
        sceneLoader = FindObjectOfType<SceneLoader>();
    }

    public void Defeted()
    {
        BoxCollider2D collider = GetComponent<BoxCollider2D>();
        collider.enabled = false;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player"))
        {
            if (Remember)
            {
                sceneLoader.LoadCombatScene(enemies, this);
            }
            else
            {
                sceneLoader.LoadCombatScene(enemies);
            }
        }
    }
}
