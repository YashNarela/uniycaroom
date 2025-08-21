using UnityEngine;
using Unity.Netcode;

public class StrikerControllerNet : NetworkBehaviour
{
    public float strikerSpeed = 100f;
    public float maxForceMagnitude = 30f;
    public Transform strikerForceField;
    public UnityEngine.UI.Slider strikerSlider;

    Rigidbody2D rb;
    bool isCharging = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (!IsOwner) return;

        // Input, charging, striking logic (can use your existing UI)
        if (Input.GetMouseButtonDown(0)) OnMouseDown();
        if (Input.GetMouseButton(0)) OnMouseDrag();
        if (Input.GetMouseButtonUp(0)) StartCoroutine(OnMouseUp());
    }

    void OnMouseDown()
    {
        if (rb.velocity.magnitude > 0.1f) return;
        isCharging = true;
        strikerForceField.gameObject.SetActive(true);
    }

    System.Collections.IEnumerator OnMouseUp()
    {
        if (!isCharging) yield break;
        strikerForceField.gameObject.SetActive(false);
        isCharging = false;
        yield return new WaitForSeconds(0.1f);

        Vector3 direction = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        direction.z = 0f;
        float forceMagnitude = direction.magnitude * strikerSpeed;
        forceMagnitude = Mathf.Clamp(forceMagnitude, 0f, maxForceMagnitude);

        rb.AddForce(direction.normalized * forceMagnitude, ForceMode2D.Impulse);

        yield return new WaitForSeconds(0.1f);
        yield return new WaitUntil(() => rb.velocity.magnitude < 0.1f);

        // End turn
        if (IsOwner)
            NotifyEndTurnServerRpc();
    }

    void OnMouseDrag()
    {
        if (!isCharging) return;
        Vector3 direction = transform.position - Camera.main.ScreenToWorldPoint(Input.mousePosition);
        direction.z = 0f;
        strikerForceField.LookAt(transform.position + direction);
        float scaleValue = Vector3.Distance(transform.position, transform.position + direction / 4f);
        strikerForceField.localScale = Vector3.one * Mathf.Min(scaleValue, 1f);
    }

    [ServerRpc]
    void NotifyEndTurnServerRpc()
    {
        MultiplayerGameManager.Instance.NextTurn();
    }

    public void ResetStrikerForNextPlayer()
    {
        rb.velocity = Vector2.zero;
        // Place striker at start position for next player
        transform.position = MultiplayerGameManager.Instance.strikerStartPos.position;
    }
}