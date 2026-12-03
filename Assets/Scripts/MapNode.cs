using UnityEngine;
using UnityEngine.UI;
using static StageManager;

public class MapNode : MonoBehaviour
{
    public GameObject roomPrefab;
    public RectTransform mapParent;

    public float spacingX = 120f;
    public float spacingY = 120f;

    public Color lineColor = new Color(0.3f, 0.3f, 0.3f); // 선 색
    public float lineWidth = 4f;                           // 선 두께
    public ScrollRect scrollRect;

    public GameObject battlePrefab;
    public GameObject shopPrefab;
    public GameObject encounterPrefab;
    public bool generateOnStart = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (generateOnStart) OnClicked();
    }
    GameObject PrefabFor(RoomType type)
    {
        GameObject prefab = null;
        if (type == RoomType.Battle) prefab = battlePrefab;
        if (type == RoomType.Shop) prefab = shopPrefab;
        if (type == RoomType.Encounter) prefab = encounterPrefab;

        return prefab != null ? prefab : roomPrefab;
    }

    // Update is called once per frame
    void Update()
    {

    }

    public void OnClicked()
    {
        foreach (Transform child in mapParent)
        {
            Destroy(child.gameObject);
        }

        mapParent.sizeDelta = new Vector2(mapParent.sizeDelta.x, 18 * spacingY);

        bool[,] map = new bool[15, 7]; //가로 7, 세로 15
        bool[,,] link = new bool[15, 7, 7];
        Vector2[,] positions = new Vector2[15, 7]; //점이 실제로 찍힌 화면 위치

        RoomType[,] types = new RoomType[15, 7];

        for (int p = 0; p < 4; p++)
        {
            int room = 3;
            for (int i = 0; i < 15; i++) //길 하나 생성
            {
                map[i, room] = true;
                int min = -1, max = 2;
                if (room == 0) min = 0;
                if (room == 6) max = 1;
                if (room > 0 && link[i, room - 1, room]) min = 0;
                if (room < 6 && link[i, room + 1, room]) max = 1;
                int test = Random.Range(min, max);

                if (i < 14) link[i, room, room + test] = true;

                room += test;
            }
        }
        for (int f = 14; f >= 0; f--)
        {
            string line = $"{f + 1}층: ";

            for (int c = 0; c < 7; c++)
            {
                if (map[f, c])
                {
                    line += "1 ";

                    if (f == 0)
                    {
                        types[f, c] = RoomType.Battle;
                    }
                    else
                    {
                        types[f, c] = (RoomType)Random.Range(0, 3);
                    }
                    GameObject prefab = PrefabFor(types[f, c]);
                    GameObject dot = Instantiate(prefab, mapParent);

                    Image img = dot.GetComponent<Image>();
                    if (prefab == roomPrefab && img != null)
                    {
                        if (types[f, c] == RoomType.Battle) img.color = Color.red;
                        if (types[f, c] == RoomType.Shop) img.color = Color.yellow;
                        if (types[f, c] == RoomType.Encounter) img.color = Color.cyan;
                    }

                    dot.AddComponent<RoomNode>().type = types[f, c];

                    RectTransform rt = dot.GetComponent<RectTransform>();
                    float jitterX = Random.Range(-35f, 35f);
                    float jitterY = Random.Range(-10f, 10f);
                    rt.anchoredPosition = new Vector2((c - 3) * spacingX + jitterX, (f - 7) * spacingY + jitterY);
                    positions[f, c] = rt.anchoredPosition;
                }
                else line += "0 ";
            }

            Debug.Log(line);
        }

        for (int f = 0; f < 14; f++)
        {
            for (int from = 0; from < 7; from++)
            {
                for (int to = 0; to < 7; to++)
                {
                    if (!link[f, from, to]) continue;

                    DrawLine(positions[f, from], positions[f + 1, to]);
                }
            }
        }

        GameObject boss = Instantiate(roomPrefab != null ? roomPrefab : battlePrefab, mapParent);
        RectTransform bossRt = boss.GetComponent<RectTransform>();
        bossRt.anchoredPosition = new Vector2(0, (15 - 7) * spacingY);
        bossRt.sizeDelta *= 2;

        for (int c = 0; c < 7; c++)
        {
            if (map[14, c]) DrawLine(positions[14, c], bossRt.anchoredPosition);
        }
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    void DrawLine(Vector2 a, Vector2 b)
    {
        GameObject line = new GameObject("Line", typeof(RectTransform), typeof(Image));
        line.transform.SetParent(mapParent, false);
        line.GetComponent<Image>().color = lineColor;

        Vector2 dir = b - a;
        RectTransform lr = line.GetComponent<RectTransform>();
        lr.anchoredPosition = (a + b) / 2;
        lr.sizeDelta = new Vector2(dir.magnitude, lineWidth);
        lr.localEulerAngles = new Vector3(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);
        lr.SetAsFirstSibling();
    }
}
