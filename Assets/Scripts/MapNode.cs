using UnityEngine;
using UnityEngine.UI;

public class MapNode : MonoBehaviour
{
    public GameObject roomPrefab;
    public RectTransform mapParent;

    public float spacingX = 120f;
    public float spacingY = 120f;

    public Color lineColor = new Color(0.3f, 0.3f, 0.3f); // 선 색
    public float lineWidth = 4f;                           // 선 두께
    public ScrollRect scrollRect;

    public int[] stagesPerAct = { 5, 7, 9 };
    public int currentAct = 0;
    public int laneCount = 3;
    public int pathCount = 2;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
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

        //#이번에 바꿈 이번 막의 스테이지 수 꺼내기 (막 번호가 범위를 벗어나도 에러 안 나게 0 ~ 마지막 막 사이로 고정)
        int act = Mathf.Clamp(currentAct, 0, stagesPerAct.Length - 1);
        int stageCount = stagesPerAct[act];

        //#이번에 바꿈 화면 가운데에 오도록 맞출 기준 (가로 칸의 가운데, 세로 스테이지의 가운데)
        float laneCenter = (laneCount - 1) / 2f;
        float stageCenter = (stageCount - 1) / 2f;

        mapParent.sizeDelta = new Vector2(mapParent.sizeDelta.x, (stageCount + 3) * spacingY); //#이번에 바꿈 스테이지 + 보스 + 위아래 여유

        bool[,] map = new bool[stageCount, laneCount]; //#이번에 바꿈 [스테이지, 칸]
        bool[,,] link = new bool[stageCount, laneCount, laneCount]; //#이번에 바꿈
        Vector2[,] positions = new Vector2[stageCount, laneCount]; //#이번에 바꿈 점이 실제로 찍힌 화면 위치

        for (int p = 0; p < pathCount; p++) //#이번에 바꿈
        {
            int room = Random.Range(0, laneCount); //#이번에 바꿈
            for (int i = 0; i < stageCount; i++) //#이번에 바꿈 길 하나 생성
            {
                map[i, room] = true;
                int min = -1, max = 2;
                if (room == 0) min = 0;
                if (room == laneCount - 1) max = 1; //#이번에 바꿈
                if (room > 0 && link[i, room - 1, room]) min = 0;
                if (room < laneCount - 1 && link[i, room + 1, room]) max = 1; //#이번에 바꿈
                int test = Random.Range(min, max);

                if (i < stageCount - 1) link[i, room, room + test] = true; //#이번에 바꿈

                room += test;
            }
        }
        for (int f = stageCount - 1; f >= 0; f--) //#이번에 바꿈
        {
            string line = $"{f + 1}층: ";

            for (int c = 0; c < laneCount; c++) //#이번에 바꿈
            {
                if (map[f, c])
                {
                    line += "1 ";

                    GameObject dot = Instantiate(roomPrefab, mapParent);
                    RectTransform rt = dot.GetComponent<RectTransform>();
                    float jitterX = Random.Range(-35f, 35f);
                    float jitterY = Random.Range(-10f, 10f);
                    rt.anchoredPosition = new Vector2((c - laneCenter) * spacingX + jitterX, (f - stageCenter) * spacingY + jitterY); //#이번에 바꿈
                    positions[f, c] = rt.anchoredPosition; //선 그릴 때 쓰려고 위치 저장
                }
                else line += "0 ";
            }

            Debug.Log(line);
        }

        //기록해 둔 연결마다 선 그리기
        for (int f = 0; f < stageCount - 1; f++) //#이번에 바꿈
        {
            for (int from = 0; from < laneCount; from++) //#이번에 바꿈
            {
                for (int to = 0; to < laneCount; to++) //#이번에 바꿈
                {
                    if (!link[f, from, to]) continue;

                    DrawLine(positions[f, from], positions[f + 1, to]);
                }
            }
        }
        //보스 점 찍기: 맨 위층보다 한 칸 더 위, 가로는 가운데
        GameObject boss = Instantiate(roomPrefab, mapParent);
        RectTransform bossRt = boss.GetComponent<RectTransform>();
        bossRt.anchoredPosition = new Vector2(0, (stageCount - stageCenter) * spacingY); //#이번에 바꿈 마지막 스테이지 한 칸 위
        bossRt.sizeDelta *= 2;

        for (int c = 0; c < laneCount; c++) //#이번에 바꿈
        {
            if (map[stageCount - 1, c]) DrawLine(positions[stageCount - 1, c], bossRt.anchoredPosition); //#이번에 바꿈
        }
        Canvas.ForceUpdateCanvases();
        scrollRect.verticalNormalizedPosition = 0f;
    }

    //점 a와 점 b 사이에 선(얇고 긴 이미지) 하나 그리기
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
