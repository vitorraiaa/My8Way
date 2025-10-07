using UnityEngine;
using UnityEngine.InputSystem; // novo Input System


[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    private Rigidbody2D rb;
    AudioSource audio;
    [SerializeField] private float speed = 5f;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        audio = GetComponent<AudioSource>();

    }

    void FixedUpdate()
    {
        int x = (Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed ? 1 : 0)
              - (Keyboard.current.leftArrowKey.isPressed  || Keyboard.current.aKey.isPressed ? 1 : 0);

        int y = (Keyboard.current.upArrowKey.isPressed    || Keyboard.current.wKey.isPressed ? 1 : 0)
              - (Keyboard.current.downArrowKey.isPressed  || Keyboard.current.sKey.isPressed ? 1 : 0);

        Vector2 dir = new Vector2(x, y);
        if (dir.sqrMagnitude > 1f) dir.Normalize();

        rb.MovePosition(rb.position + dir * speed * Time.fixedDeltaTime);
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag == "Coletável")
        {
            Destroy(other.gameObject);
            audio.Play();
            GameController.Collect();
        }
    }


}
