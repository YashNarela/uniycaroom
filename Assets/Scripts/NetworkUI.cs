using UnityEngine;
using UnityEngine.UI;
using Unity.Netcode;

public class NetworkUI : MonoBehaviour
{
    public Button hostBtn, clientBtn;
    //public InputField ipAddressInput;

    void Start()
    {
        hostBtn.onClick.AddListener(() => NetworkManager.Singleton.StartHost());
        clientBtn.onClick.AddListener(() => {
            //if (!string.IsNullOrEmpty(ipAddressInput.text))
            //{
            //    Unity.Netcode.Transports.UTP.UnityTransport transport = NetworkManager.Singleton.GetComponent<Unity.Netcode.Transports.UTP.UnityTransport>();
            //    transport.ConnectionData.Address = ipAddressInput.text;
            //}
            NetworkManager.Singleton.StartClient();
        });
    }
}