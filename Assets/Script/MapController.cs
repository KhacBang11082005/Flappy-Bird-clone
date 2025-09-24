using UnityEngine;

public class MapScroller : MonoBehaviour
{
    public float scrollSpeed = 2f;
    public float resetPositionX = -20f; // Vị trí bên trái để reset
    public float startPositionX = 20f;  // Vị trí bên phải để lặp lại

    void Update()
    {
        // Di chuyển đối tượng sang trái
        transform.Translate(Vector2.left * scrollSpeed * Time.deltaTime);

        // Nếu đi quá bên trái thì dịch nó về bên phải
        if (transform.position.x <= resetPositionX)
        {
            Vector3 newPos = transform.position;
            newPos.x = startPositionX;
            transform.position = newPos;
        }
    }
}
