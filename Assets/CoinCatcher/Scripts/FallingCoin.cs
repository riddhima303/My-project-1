using UnityEngine;

public class FallingCoin : MonoBehaviour
{
    private float fallSpeed;
    private bool resolved;

    public void Initialize(float speed)
    {
        fallSpeed = speed;
    }

    private void Update()
    {
        if (resolved) return;
        transform.position += Vector3.down * fallSpeed * Time.deltaTime;
        transform.Rotate(0f, 220f * Time.deltaTime, 0f, Space.World);
        if (transform.position.y <= 0.35f)
        {
            resolved = true;
            if (CoinCatcherGame.Instance != null) CoinCatcherGame.Instance.CoinMissed();
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (resolved || !other.GetComponent<CoinCatcherPlayer>()) return;
        resolved = true;
        if (CoinCatcherGame.Instance != null) CoinCatcherGame.Instance.CoinCaught();
        Destroy(gameObject);
    }
}
