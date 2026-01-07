using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public float speed = 5f;
    float defaultSpeed;
    public int health = 10;
    public int maxHealth;
    public TMP_Text HealthText;

    private SpriteRenderer playerRenderer;

    void Start()
    {
        playerRenderer = GetComponent<SpriteRenderer>();
        UpdateHealthText();
        defaultSpeed = speed;
        maxHealth = health;
    }

    void Update()
    {
        if (health > 0) MovePlayer();
        else
        {
            StopAllCoroutines();
            return;
        }
    }

    private void MovePlayer()
    {
        Vector3 move = Vector3.zero;
        if (Keyboard.current.aKey.isPressed) move.x = -1;
        if (Keyboard.current.dKey.isPressed) move.x = 1;
        if (Keyboard.current.wKey.isPressed) move.y = 1;
        if (Keyboard.current.sKey.isPressed) move.y = -1;

        transform.position += move.normalized * speed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Spike spike = collision.GetComponent<Spike>();
        Heal heal = collision.GetComponent<Heal>();
        Speed speed = collision.GetComponent<Speed>();
        if (spike != null && health > 0)
        {
            health -= spike.damage;
            this.speed=defaultSpeed;
            UpdateHealthText();

            if (health <= 0)
            {
                playerRenderer.color = Color.red;
            }
            else
            {
                StartCoroutine(ColorChanger(0.2f, Color.red));
            }
        }
        else if (heal != null && health > 0)
        {
            health += heal.damage;
            UpdateHealthText();
            StartCoroutine(ColorChanger(0.2f, Color.green));
        }
        else if (speed != null && health > 0)
        {
            this.speed += this.speed * speed.percent;
        }
    }

    private void UpdateHealthText()
    {
        if (health <= 0) HealthText.text = "Health: Game Over";
        else HealthText.text = "Health: " + health;
    }

    private IEnumerator ColorChanger(float duration, Color color)
    {
        playerRenderer.color = color;
        yield return new WaitForSeconds(duration);
        if (health > 0) playerRenderer.color = Color.white;
    }
}
