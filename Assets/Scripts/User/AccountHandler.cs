using System;
using UnityEngine;

public class AccountHandler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    [Serializable]
    public class User
    {
        public string uuid;
        public string username;
    }

    [Serializable]
    public class TokenData
    {
        public string authority;
        public string client_id;
        public bool used2FA;
        public User user;
        public long iat;
        public double exp;
    }

    public void parseToken(string token)
    {
        string userDataB64 = token.Split(".")[1];
        string userData = Base64Helper.FromBase64(userDataB64);

        TokenData data = JsonUtility.FromJson<TokenData>(userData);

        Debug.Log("USER SIGNED IN");
        Debug.Log(data.user.username);
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
