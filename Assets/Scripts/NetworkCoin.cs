using UnityEngine;
using Unity.Netcode;

public class NetworkCoin : NetworkBehaviour
{
    // Add NetworkTransform component for smooth sync
    // Destroy on pocket via BoardScript

    public void Pocket()
    {
        if (IsServer)
            GetComponent<NetworkObject>().Despawn();
    }
}