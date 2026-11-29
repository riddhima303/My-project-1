using UnityEngine;
using UnityEngine.InputSystem;

public class CoinCatcherPlayer : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float horizontalLimit = 7f;

    private void Update()
    {
        if (CoinCatcherGame.Instance == null || CoinCatcherGame.Instance.IsGameOver) return;
        float direction = 0f;
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null)
        {
            if (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed) direction -= 1f;
            if (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed) direction += 1f;
        }
        Vector3 position = transform.position;
        position.x = Mathf.Clamp(position.x + direction * moveSpeed * Time.deltaTime, -horizontalLimit, horizontalLimit);
        transform.position = position;
    }
}
