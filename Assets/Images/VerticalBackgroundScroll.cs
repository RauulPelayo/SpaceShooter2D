using UnityEngine;

public class VerticalBackgroundScroll : MonoBehaviour
{
    [SerializeField] private float scrollSpeed = 2f;
    [SerializeField] private float tileHeight = 10f;

    private void Update()
    {
        transform.position += Vector3.down * (scrollSpeed * Time.deltaTime);

        if (transform.position.y <= -tileHeight)
        {
            transform.position += new Vector3(0f, tileHeight * 2f, 0f);
        }
    }
}