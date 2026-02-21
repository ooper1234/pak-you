using System;
using Unity.VisualScripting;
using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Movement : MonoBehaviour
{           // Start is called once before the first execution of Update after the MonoBehaviour is created
    public bool miParang = false;
    private Rigidbody _rb;
    public float speed = 6.0f;
    public float pushpower = 10.0f;
    public GameObject powerupindicator;
    [Range(2, 10)] public int NiggaCooldown = 9;
    public float puindicatorouttime = 3;
    private GameObject _focalpoint;
    private float initpowertime = 0f;
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _focalpoint = GameObject.Find("FocalPoint");
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
      float verticalInput = Input.GetAxis("Vertical");
      _rb.AddForce(_focalpoint.transform.forward * (verticalInput * speed * Time.deltaTime));
      powerupindicator.transform.position = transform.position;
        if (miParang == true &&(NiggaCooldown - (Time.time - initpowertime)) < puindicatorouttime)
        {
            Debug.Log("Running out!");
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("PowerUp"))
        {
            miParang = true;
            Destroy(other.gameObject);
            StartCoroutine(PowerUpCooldown());
            powerupindicator.SetActive(true);
            initpowertime = Time.time;
        }
    }
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Enemy") && miParang == true)
        {
            Rigidbody enemyRb = other.gameObject.GetComponent<Rigidbody>();
            Vector3 getawaypls = other.transform.position - transform.position;
            enemyRb.AddForce(getawaypls.normalized * pushpower, ForceMode.Impulse);
        }
    }
    IEnumerator PowerUpCooldown()
    {
        yield return new WaitForSeconds(NiggaCooldown);

        powerupindicator.SetActive(false);
        miParang = false;
    }
}
