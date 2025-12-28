using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class coinController : MonoBehaviour
{
    public int value = 1; // How much gold this coin gives



    private void OnTriggerEnter(Collider other)
    {
        // Check if the object hitting the coin is the Player
        if (other.CompareTag("Player"))
        {
            // 1. Tell GameManager to add money
            GameManager.Instance.AddMoney(value);

            // 2. Play Sound (Optional - add later)
            // AudioSource.PlayClipAtPoint(collectSound, transform.position);

            // 3. Destroy this coin object
            Destroy(gameObject);
        }
    }
    /// <summary>
    /// //
    /// </summary>
    public float rotationSpeed = 80f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // Rotate 360 degrees around the Y axis continuously
        transform.Rotate(Vector3.up * rotationSpeed * Time.deltaTime);
    }
}
