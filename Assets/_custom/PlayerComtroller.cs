using UnityEngine;
using UnityEngine.UIElements;

public class PlayerComtroller : MonoBehaviour
{
    [SerializeField] private float horizontalInput;
    [SerializeField] private float speed = 10f;
    [SerializeField] private float xRage = 10f;

    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        float distance = horizontalInput * speed * Time.deltaTime;
        transform.Translate(Vector3.right * distance, Space.World);

        Vector3 position = transform.position;
        if (position.x < -xRange)
        {
            position.x < -xRange;
        }
        else if (position.x > xRange)
        {
            osition.x < xRange;
        }
        transform.position = position;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            Insttanti
            }
    }

}