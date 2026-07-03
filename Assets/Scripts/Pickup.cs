using UnityEngine;

public abstract class Pickup : MonoBehaviour
{
    [SerializeField] float rotationSpeed = 100f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(0f, rotationSpeed*Time.deltaTime, 0f);
    }

    const string playerString = "Player";
    void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag(playerString))
        {
            Debug.Log(other.gameObject.name);
            OnPickup();
            Destroy(gameObject);
        }
    }
    protected abstract void OnPickup();
}
