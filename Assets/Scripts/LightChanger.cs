using UnityEngine;

public class LightChanger : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        this.gameObject.transform.Rotate((Vector3.up * 0.5f) * Time.deltaTime, Space.Self);
    }

    
}
