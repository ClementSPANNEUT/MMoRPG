using UnityEngine;
using UnityEngine.UI;

public class ManagePlayerDistance : MonoBehaviour
{
    public GameObject player;

    private SpriteRenderer sr;

    private bool TextIsEnabled = false;

    public Text dialogue;

    public Image Text;

    public string text;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        Text.enabled = false;
        dialogue.enabled = false;
    }

    void Update()
    {
        float distance = Vector2.Distance(transform.position, player.transform.position);

        if (distance < 1.5f)
        {
            sr.enabled = true;
        }
        else
        {
            sr.enabled = false;
        }

        if (distance <1.5f && Input.GetKeyDown(KeyCode.Space) && TextIsEnabled == false)
        {
            Text.enabled = true;
            dialogue.enabled = true;
            TextIsEnabled = true;
            dialogue.text = text;
        }
        else if (distance <1.5f && Input.GetKeyDown(KeyCode.Space) && TextIsEnabled == true)
        {
            Text.enabled = false;
            dialogue.enabled = false;
            TextIsEnabled = false;
        }
        else if (distance >1.5f && TextIsEnabled == true)
        {
            Text.enabled = false;
            dialogue.enabled = false;
            TextIsEnabled = false;
        }
    }
}