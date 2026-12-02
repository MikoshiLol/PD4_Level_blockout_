using TMPro;
using UnityEngine;

public class CoinCounter : MonoBehaviour
{
    public static CoinCounter instance;

    [SerializeField] TMP_Text coinText;
    public int total = 5;

    int collected;

    private void Awake()
    {
        instance = this;

        if (coinText == null)
            coinText = GetComponent<TMP_Text>();
    }

    private void Start()
    {
        coinText.text = "Coins: 0/" + total;
    }

    public void AddCoin()
    {
        collected++;
        coinText.text = "Coins: " + collected + "/" + total;
    }
}