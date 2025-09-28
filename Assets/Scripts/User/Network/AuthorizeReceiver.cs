using UnityEngine;
using System;
using System.Net;
using System.Threading;
using System.Collections.Concurrent;

public class AuthorizeReceiver : MonoBehaviour
{
    private HttpListener httpListener;
    private Thread listenerThread;
    public int port = 2137;

    [Header("Assign in Inspector")]
    public GameObject SSOController;

    private readonly ConcurrentQueue<string> tokenQueue = new ConcurrentQueue<string>();

    void Start()
    {
        listenerThread = new Thread(StartServer)
        {
            IsBackground = true
        };
        listenerThread.Start();
    }

    void StartServer()
    {
        httpListener = new HttpListener();
        httpListener.Prefixes.Add($"http://*:{port}/");
        httpListener.Start();

        while (httpListener.IsListening)
        {
            try
            {
                HttpListenerContext context = httpListener.GetContext();
                ThreadPool.QueueUserWorkItem(HandleRequest, context);
            }
            catch (Exception ex)
            {
                Debug.LogError("Listener error: " + ex);
                break;
            }
        }
    }

    void HandleRequest(object obj)
    {
        var context = (HttpListenerContext)obj;
        var request = context.Request;
        string token = request.QueryString["access_token"];

        if (!string.IsNullOrEmpty(token))
        {
            tokenQueue.Enqueue(token);
        }
        else
        {
            Debug.Log("Request received without token.");
        }
    }

    void Update()
    {
        while (tokenQueue.TryDequeue(out string token))
        {
            if (SSOController != null)
            {
                AccountHandler account = SSOController.GetComponent<AccountHandler>();
                if (account != null)
                {
                    account.parseToken(token);
                }
                else
                {
                    Debug.LogError("No AccountHandler found on SSOController!");
                }
            }
            else
            {
                Debug.LogError("SSOController not assigned in Inspector!");
            }
        }
    }

    void OnApplicationQuit()
    {
        if (httpListener != null && httpListener.IsListening)
        {
            httpListener.Stop();
            httpListener.Close();
        }

        if (listenerThread != null && listenerThread.IsAlive)
        {
            listenerThread.Abort();
        }
    }
}
