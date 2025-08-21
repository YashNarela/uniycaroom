using UnityEngine;
using TMPro;
using Unity.Netcode;

public class BoardScriptNet : NetworkBehaviour
{
    [SerializeField] TextMeshProUGUI popUpText;

    private void Start()
    {
        if (popUpText == null)
            popUpText = GameObject.Find("UpdatesText").GetComponent<TextMeshProUGUI>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!IsServer) return; // Only server processes

        int currentPlayer = MultiplayerGameManager.Instance.GetCurrentPlayerIndex();

        switch (other.gameObject.tag)
        {
            case "Striker":
                MultiplayerGameManager.Instance.AddScoreServerRpc(currentPlayer, -1);
                ShowPopUpClientRpc("Striker Lost! -1 to Player " + (currentPlayer + 1));
                break;

            case "Black":
                MultiplayerGameManager.Instance.AddScoreServerRpc(currentPlayer, 1);
                ShowPopUpClientRpc("Black Coin Entered! +1 to Player " + (currentPlayer + 1));
                other.GetComponent<NetworkCoin>().Pocket();
                break;

            case "White":
                MultiplayerGameManager.Instance.AddScoreServerRpc(currentPlayer, 1);
                ShowPopUpClientRpc("White Coin Entered! +1 to Player " + (currentPlayer + 1));
                other.GetComponent<NetworkCoin>().Pocket();
                break;

            case "Queen":
                MultiplayerGameManager.Instance.AddScoreServerRpc(currentPlayer, 2);
                ShowPopUpClientRpc("Queen Entered! +2 to Player " + (currentPlayer + 1));
                other.GetComponent<NetworkCoin>().Pocket();
                break;
        }
    }

    [ClientRpc]
    void ShowPopUpClientRpc(string text)
    {
        StartCoroutine(TextPopUp(text));
    }

    System.Collections.IEnumerator TextPopUp(string text)
    {
        popUpText.text = text;
        popUpText.gameObject.SetActive(true);
        yield return new WaitForSeconds(3f);
        popUpText.gameObject.SetActive(false);
    }
}