using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;

    private void Update()
    {
        Keyboard k = Keyboard.current;
        Vector3 dir = Vector3.zero;

        if (k.wKey.isPressed || k.upArrowKey.isPressed) dir.y += 1;
        if (k.sKey.isPressed || k.downArrowKey.isPressed) dir.y -= 1;
        if (k.aKey.isPressed || k.leftArrowKey.isPressed) dir.x -= 1;
        if (k.dKey.isPressed || k.rightArrowKey.isPressed) dir.x += 1;

        transform.position += dir.normalized * speed * Time.deltaTime;
    }
}
