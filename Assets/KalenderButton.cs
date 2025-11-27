using UnityEngine;
using TMPro;

public class KalenderButton : MonoBehaviour
{
    public TextMeshProUGUI daytext;
    public TextMeshProUGUI kmtext;

    public GameObject wrap;
    public GameObject inside;

    public void Init(int day, float kms)
    {
        daytext.text = $"{day}.";
        kmtext.text = $"{kms} km";

        wrap.SetActive(true);
        inside.SetActive(false);
    }

    public void Open()
    {
        wrap.SetActive(false);
        inside.SetActive(true);
    }
}
