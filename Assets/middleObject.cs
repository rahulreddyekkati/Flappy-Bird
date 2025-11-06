using UnityEngine;

public class middleObject : MonoBehaviour
{
    public score scoreScript;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreScript = FindObjectOfType<score>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        scoreScript.addScore(1);
    }
}
