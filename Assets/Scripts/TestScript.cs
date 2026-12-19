using UnityEngine;

public class TestScript : MonoBehaviour
{


    [SerializeField] private SpriteRenderer spriteRender;

    [SerializeField] private Sprite[] idleFrames;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        var a = idleFrames;

        spriteRender.sprite = idleFrames[0];
    }

    // Update is called once per frame
    void Update()
    {

    }
}
