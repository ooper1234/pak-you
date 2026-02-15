using UnityEngine;

public class Enemy : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed;
    private Rigidbody _enemyrb;
    private GameObject _player;
    private void Start()
    {
        _enemyrb = GetComponent<Rigidbody>();
        _player = GameObject.Find("player");
    }

    // Update is called once per frame
    private void Update()
    {
        Vector3 lookDirection = (_player.transform.position - transform.position).normalized;
        
        _enemyrb.AddForce(lookDirection * speed * Time.deltaTime);

        if (transform.position.y < -10)
        {
            GameObject.Find("SpawnManager").GetComponent<SpawnManager>().CountEnemies();
            Destroy(gameObject);
        }
    }
}
