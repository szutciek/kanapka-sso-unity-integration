using UnityEngine;

public class Authorize : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.OpenURL("https://sso.kanapka.eu/authorize?response_type=token&client_id=totemtest&redirect_uri=http://localhost:2137&state=t0t3m");
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
