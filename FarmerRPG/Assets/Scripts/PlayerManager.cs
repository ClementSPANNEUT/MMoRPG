using UnityEngine;
using UnityEngine.UI;
using System.Collections;

[System.Serializable]
public class Weapon
{
    public string name;
    public int damage;
    public float range;
    public float cooldown;
    public Sprite weaponSprite;
}


public class PlayerManager : MonoBehaviour
{

    public GameObject attackFX; // ton animation de lame
    public float fxDuration = 0.3f; // durée d'affichage en secondes

    [Header("PV")]
    public int health = 100;
    public Text healthText;

    [Header("Armes")]
    public Weapon[] weapons;
    private int currentWeaponIndex = 0;

    [Header("UI Arme")]
    public Image weaponUIImage;

    [Header("Animations")]
    public Animator animator;

    private int damage;
    private float range;
    private float cooldown;

    private float lastAttackTime;

    void Start()
    {
        EquipWeapon(0);
        UpdateHealthUI();
    }

    void Update()
    {
        HandleWeaponSwitch();

        if (Input.GetMouseButtonDown(0))
        {
            if (Time.time >= lastAttackTime + cooldown)
            {
                Attack();
                lastAttackTime = Time.time;
            }
        }
    }

    void HandleWeaponSwitch()
    {
        KeyCode[] keys = new KeyCode[] {
            KeyCode.Alpha1, KeyCode.Alpha2, KeyCode.Alpha3, KeyCode.Alpha4, KeyCode.Alpha5,
            KeyCode.Alpha6, KeyCode.Alpha7, KeyCode.Alpha8, KeyCode.Alpha9, KeyCode.Alpha0
        };

        for (int i = 0; i < keys.Length && i < weapons.Length; i++)
        {
            if (Input.GetKeyDown(keys[i]))
            {
                EquipWeapon(i);
            }
        }
    }

    void EquipWeapon(int index)
    {
        if (index < 0 || index >= weapons.Length) return;

        currentWeaponIndex = index;

        damage = weapons[index].damage;
        range = weapons[index].range;
        cooldown = weapons[index].cooldown;

        if (weaponUIImage != null && weapons[index].weaponSprite != null)
        {
            weaponUIImage.sprite = weapons[index].weaponSprite;
        }

        Debug.Log("Arme équipée: " + weapons[index].name +
                  " | Dégâts: " + damage +
                  " | Range: " + range +
                  " | Cooldown: " + cooldown);
    }

    void Attack()
    {
        if (animator != null)
        {
            animator.SetTrigger("Attack");
        }

        if (attackFX != null)
        {
            StartCoroutine(ShowAttackFX());
        }

        Enemy[] enemies = FindObjectsOfType<Enemy>();
        foreach (Enemy e in enemies)
        {
            float distance = Vector3.Distance(transform.position, e.transform.position);
            if (distance <= range)
            {
                e.TakeDamage(damage);
            }
        }
    }

    IEnumerator ShowAttackFX()
    {
        if (attackFX == null) yield break;

        float baseRange = 3f;
        float scaleFactor = range / baseRange;
        attackFX.transform.localScale = new Vector3(scaleFactor, scaleFactor, scaleFactor);

        attackFX.SetActive(true);

        Animator fxAnimator = attackFX.GetComponent<Animator>();
        float duration = fxDuration;
        if (fxAnimator != null && fxAnimator.runtimeAnimatorController != null)
        {
            AnimatorClipInfo[] clipInfo = fxAnimator.GetCurrentAnimatorClipInfo(0);
            if (clipInfo.Length > 0)
            {
                duration = clipInfo[0].clip.length / fxAnimator.speed;
            }
        }

        yield return new WaitForSeconds(duration);

        attackFX.SetActive(false);
    }

    public void TakeDamage(int amount)
    {
        health -= amount;
        if (health < 0) health = 0;
        UpdateHealthUI();

        if (animator != null)
        {
            animator.SetTrigger("Hit");
        }

        if (health <= 0)
        {
            Debug.Log("Player mort");
        }
    }

    void UpdateHealthUI()
    {
        if (healthText != null)
        {
            healthText.text = "HP: " + health;
        }
    }
}