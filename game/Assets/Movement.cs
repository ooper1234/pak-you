using UnityEngine;

public class Movement : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Rigidbody _rb;
    public float speed = 6.0f;
    private GameObject _focalpoint;
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _focalpoint = GameObject.Find("FocalPoint");
    }

    // Update is called once per frame
    private void Update()
    {
      float verticalInput = Input.GetAxis("Vertical");
      _rb.AddForce(_focalpoint.transform.forward *verticalInput* speed * Time.deltaTime);
    }
}
