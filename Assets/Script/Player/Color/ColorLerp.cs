using UnityEngine;
using UnityEngine.UI;

public class ColorLerp : MonoBehaviour
{
    Image image;
    [SerializeField][Range(0f, 1f)] float lerpTime;
    [SerializeField] Color[] myColor;

    int colorIndex = 0;

    float t = 0f;

    // Start is called before the first frame update
    void Start()
    {
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        image.color = Color.Lerp(myColor[colorIndex], myColor[(colorIndex + 1) % myColor.Length], t);

        t += lerpTime * Time.deltaTime;

        if (t > 1f)
        {
            t = 0f;
            colorIndex = (colorIndex + 1) % myColor.Length;
        }
    }
}
