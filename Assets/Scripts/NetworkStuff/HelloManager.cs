using Unity.Netcode;
using UnityEngine;

/// <summary>
/// Add this component to the same GameObject as
/// the NetworkManager component.
/// </summary>
public class HelloManager : MonoBehaviour
{
    private NetworkManager networkManager;

    private void Awake()
    {
        networkManager = GetComponent<NetworkManager>();
    }

    private void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10, 10, 300, 300));
        if (!networkManager.IsClient && !networkManager.IsServer)
        {
            StartButtons();
        }
        else
        {
            StatusLabels();
        }

        GUILayout.EndArea();
    }

    private void StartButtons()
    {
        GUIStyle bigButtonStyle = new GUIStyle(GUI.skin.button);
        bigButtonStyle.fontSize = 64;
        bigButtonStyle.alignment = TextAnchor.MiddleCenter;
        bigButtonStyle.padding = new RectOffset(30, 30, 15, 15);

        if (GUILayout.Button("Host", bigButtonStyle))
            networkManager.StartHost();

        if (GUILayout.Button("Client", bigButtonStyle))
            networkManager.StartClient();

        if (GUILayout.Button("Server", bigButtonStyle))
            networkManager.StartServer();
    }




    private void StatusLabels()
    {
        var mode = networkManager.IsHost ?
            "Host" : networkManager.IsServer ? "Server" : "Client";

        GUILayout.Label("Transport: " +
                        networkManager.NetworkConfig.NetworkTransport.GetType().Name);
        GUILayout.Label("Mode: " + mode);
    }
}