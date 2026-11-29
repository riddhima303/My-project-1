using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class CoinCatcherGame : MonoBehaviour
{
    public static CoinCatcherGame Instance { get; private set; }
    public bool IsGameOver { get; private set; }
    private GameObject basket;
    private Text scoreText;
    private Text missesText;
    private Text hintText;
    private Transform uiRoot;
    private int score;
    private int misses;
    private Coroutine spawning;

    private void Awake() { Instance = this; }
    public void SetBasket(GameObject value) { basket = value; }
    public void SetHud(Text scoreHud, Text missesHud, Text hintHud, Transform root)
    {
        scoreText = scoreHud; missesText = missesHud; hintText = hintHud; uiRoot = root;
    }

    public void StartGame()
    {
        score = 0; misses = 0; IsGameOver = false;
        UpdateHud();
        if (hintText != null) hintText.text = "←  →   Move basket";
        if (basket != null) basket.transform.position = new Vector3(0f, 0.35f, -1f);
        foreach (FallingCoin coin in FindObjectsByType<FallingCoin>()) Destroy(coin.gameObject);
        if (spawning != null) StopCoroutine(spawning);
        spawning = StartCoroutine(SpawnCoins());
    }

    private IEnumerator SpawnCoins()
    {
        while (!IsGameOver)
        {
            SpawnCoin();
            float interval = Mathf.Max(0.42f, 1.15f - score * 0.015f);
            yield return new WaitForSeconds(interval);
        }
    }

    private void SpawnCoin()
    {
        GameObject coin = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        coin.name = "Gold Coin";
        coin.transform.position = new Vector3(Random.Range(-7.4f, 7.4f), Random.Range(9.2f, 11f), -1f);
        coin.transform.localScale = new Vector3(0.72f, 0.12f, 0.72f);
        coin.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        Material gold = CoinCatcherBootstrap.MakeMaterial(new Color(1f, 0.72f, 0.08f));
        gold.SetColor("_EmissionColor", new Color(0.32f, 0.16f, 0.01f));
        gold.EnableKeyword("_EMISSION");
        coin.GetComponent<Renderer>().material = gold;
        Collider collider = coin.GetComponent<Collider>();
        collider.isTrigger = true;
        Rigidbody body = coin.AddComponent<Rigidbody>();
        body.useGravity = false;
        body.isKinematic = true;
        FallingCoin falling = coin.AddComponent<FallingCoin>();
        falling.Initialize(Random.Range(3.4f, 5.2f) + score * 0.035f);
    }

    public void CoinCaught()
    {
        if (IsGameOver) return;
        score++;
        UpdateHud();
    }

    public void CoinMissed()
    {
        if (IsGameOver) return;
        misses++;
        UpdateHud();
        if (misses >= 5) EndGame();
    }

    private void UpdateHud()
    {
        if (scoreText != null) scoreText.text = "Score: " + score;
        if (missesText != null) missesText.text = "Missed: " + misses + " / 5";
    }

    private void EndGame()
    {
        IsGameOver = true;
        if (spawning != null) StopCoroutine(spawning);
        if (hintText != null) hintText.text = "";
        GameObject panel = new GameObject("Game Over Panel", typeof(RectTransform), typeof(Image));
        panel.transform.SetParent(uiRoot, false);
        RectTransform rect = panel.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f); rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f); rect.sizeDelta = new Vector2(440f, 290f);
        panel.GetComponent<Image>().color = new Color(0.03f, 0.07f, 0.12f, 0.94f);
        Text title = MakeChildText(panel.transform, "GAME OVER", 42, new Vector2(0, 72), new Vector2(380, 60));
        title.color = new Color(1f, 0.82f, 0.28f);
        MakeChildText(panel.transform, "Final score: " + score, 28, new Vector2(0, 15), new Vector2(380, 48));
        GameObject buttonObject = new GameObject("Restart Button", typeof(RectTransform), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(panel.transform, false);
        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.sizeDelta = new Vector2(210, 60); buttonRect.anchoredPosition = new Vector2(0, -78);
        Image image = buttonObject.GetComponent<Image>(); image.color = new Color(0.12f, 0.58f, 0.78f);
        Button button = buttonObject.GetComponent<Button>();
        button.onClick.AddListener(Restart);
        Text label = MakeChildText(buttonObject.transform, "RESTART", 24, Vector2.zero, new Vector2(210, 60));
        label.raycastTarget = false;
    }

    private Text MakeChildText(Transform parent, string value, int size, Vector2 position, Vector2 dimensions)
    {
        GameObject obj = new GameObject(value, typeof(RectTransform), typeof(Text));
        obj.transform.SetParent(parent, false);
        RectTransform rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f); rect.anchoredPosition = position; rect.sizeDelta = dimensions;
        Text text = obj.GetComponent<Text>();
        text.text = value; text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        text.fontSize = size; text.color = Color.white; text.alignment = TextAnchor.MiddleCenter;
        return text;
    }

    private void Restart()
    {
        GameObject panel = uiRoot.Find("Game Over Panel").gameObject;
        Destroy(panel);
        StartGame();
    }
}
