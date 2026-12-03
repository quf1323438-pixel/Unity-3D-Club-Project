using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

//Figma에서 가져온 화면을 스크립트와 연결해 주는 에디터 메뉴 (상단 메뉴 Spellbound)
//한 번 실행하면 Inspector 연결과 버튼 On Click이 씬에 저장되니, 실행 후 Ctrl+S 로 씬을 저장하면 된다
public static class SpellboundSetup
{
    const string BuyScreenName = "16 / 상점 / 구매";
    const string SellScreenName = "17 / 상점 / 판매";
    const string MapScreenPrefabPath = "Assets/Figma/Screens/07 _ 대본 지도 _ 기본.prefab";
    const string MapIconFolder = "Assets/Prefabs/Map";

    // ───────────────────────── 상점 ─────────────────────────

    [MenuItem("Spellbound/상점 화면 연결")]
    public static void SetupShop()
    {
        Shop shop = Object.FindAnyObjectByType<Shop>(FindObjectsInactive.Include);
        Transform buy = FindInScene(BuyScreenName);
        Transform sell = FindInScene(SellScreenName);

        if (shop == null || buy == null || sell == null)
        {
            EditorUtility.DisplayDialog("상점 화면 연결", $"씬에서 Shop 스크립트, '{BuyScreenName}', '{SellScreenName}'를 모두 찾아야 해요.", "확인");
            return;
        }

        Undo.RegisterFullObjectHierarchyUndo(buy.parent.gameObject, "상점 화면 연결");

        //진열대 안의 카드 / 가격을 위에서부터 순서대로
        List<Transform> buyCards = ChildrenStartingWith(Find(buy, "진열대"), "카드 /");
        List<Transform> buyPrices = ChildrenStartingWith(Find(buy, "진열대"), "구매 가격");
        List<Transform> sellCards = ChildrenStartingWith(Find(sell, "진열대"), "카드 /");
        List<Transform> sellPrices = ChildrenStartingWith(Find(sell, "진열대"), "판매 가격");

        //Shop 스크립트 Inspector 칸 채우기
        SerializedObject so = new SerializedObject(shop);
        so.FindProperty("ShopPanel").objectReferenceValue = buy.gameObject;
        so.FindProperty("SellPanel").objectReferenceValue = sell.gameObject;
        so.FindProperty("GoldText").objectReferenceValue = GoldNumberText(buy);
        so.FindProperty("SellGoldText").objectReferenceValue = GoldNumberText(sell);
        SetArray(so.FindProperty("PriceText"), buyPrices.ConvertAll(t => (Object)t.GetComponentInChildren<TextMeshProUGUI>(true)));
        SetArray(so.FindProperty("NameText"), buyCards.ConvertAll(t => (Object)TextIn(t, "카드 이름")));
        SetArray(so.FindProperty("SellPriceText"), sellPrices.ConvertAll(t => (Object)t.GetComponentInChildren<TextMeshProUGUI>(true)));
        SetArray(so.FindProperty("SellNameText"), sellCards.ConvertAll(t => (Object)TextIn(t, "카드 이름")));
        SetArray(so.FindProperty("SellCardObject"), sellCards.ConvertAll(t => (Object)t.gameObject));
        so.ApplyModifiedProperties();

        //카드 버튼: 구매 화면은 Select(0~3), 판매 화면은 SelectSell(0~3)
        for (int i = 0; i < buyCards.Count; i++) SetIntClick(buyCards[i], shop.Select, i);
        for (int i = 0; i < sellCards.Count; i++) SetIntClick(sellCards[i], shop.SelectSell, i);

        //가격 표시는 이제 버튼이 아니라 글자만 → 예전 Purchase 연결 지우기
        foreach (Transform p in buyPrices) ClearClick(p);

        //거래 버튼, 탭, 지도 복귀
        SetClick(Find(buy, "거래 버튼"), shop.Purchase);
        SetClick(Find(sell, "거래 버튼"), shop.Sell);
        foreach (Transform screen in new[] { buy, sell })
        {
            SetClick(Find(screen, "탭 / 구매"), shop.ShowBuy);
            SetClick(Find(screen, "탭 / 판매"), shop.ShowSell);
            SetClick(Find(screen, "버튼 / 지도 복귀"), shop.Onclick);
        }

        //게임 시작할 때는 상점이 닫혀 있게
        buy.gameObject.SetActive(false);
        sell.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(shop.gameObject.scene);
        Debug.Log($"[Spellbound] 상점 화면 연결 완료: 구매 카드 {buyCards.Count}장, 판매 카드 {sellCards.Count}장. Ctrl+S로 씬을 저장하세요.");
    }

    // ───────────────────────── 지도 ─────────────────────────

    [MenuItem("Spellbound/지도 화면 세팅")]
    public static void SetupMap()
    {
        MapNode mapNode = Object.FindAnyObjectByType<MapNode>(FindObjectsInactive.Include);
        GameObject screenPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(MapScreenPrefabPath);
        Canvas canvas = Object.FindAnyObjectByType<Canvas>(FindObjectsInactive.Include);

        if (mapNode == null || screenPrefab == null || canvas == null || mapNode.scrollRect == null)
        {
            EditorUtility.DisplayDialog("지도 화면 세팅", $"MapNode(Scroll Rect 연결 포함), Canvas, '{MapScreenPrefabPath}'가 필요해요.", "확인");
            return;
        }

        Transform canvasTr = canvas.rootCanvas.transform;
        Undo.RegisterFullObjectHierarchyUndo(canvasTr.gameObject, "지도 화면 세팅");

        //1. 지도 화면을 Canvas에 넣고 프리팹 연결을 끊은 뒤 화면에 꽉 채우기 (이미 있으면 그대로 사용)
        Transform screen = FindInScene(screenPrefab.name);
        if (screen == null)
        {
            GameObject go = (GameObject)PrefabUtility.InstantiatePrefab(screenPrefab, canvasTr);
            PrefabUtility.UnpackPrefabInstance(go, PrefabUnpackMode.Completely, InteractionMode.AutomatedAction);
            screen = go.transform;
        }
        Stretch((RectTransform)screen);

        //상점 화면보다 뒤(아래)에 그려지도록 순서 정리
        Transform shopButton = canvasTr.Find("Shop");
        if (shopButton != null) screen.SetSiblingIndex(shopButton.GetSiblingIndex());

        //2. Figma의 예시 칸, 예시 길, 현재 위치 표시는 숨기기 (지우지 않고 꺼 둠)
        Transform paper = Find(screen, "대본 두루마리 지도");
        foreach (Transform child in paper)
        {
            if (child.name.StartsWith("장면 ") || child.name.StartsWith("분기 경로") || child.name.StartsWith("현재 위치"))
                child.gameObject.SetActive(false);
        }

        //3. 종류별 아이콘 프리팹 만들기 (Figma 장면 아이콘 복사)
        if (!AssetDatabase.IsValidFolder("Assets/Prefabs")) AssetDatabase.CreateFolder("Assets", "Prefabs");
        if (!AssetDatabase.IsValidFolder(MapIconFolder)) AssetDatabase.CreateFolder("Assets/Prefabs", "Map");
        GameObject battle = MakeIconPrefab(paper, "/ 전투", "Room_Battle");
        GameObject shop = MakeIconPrefab(paper, "/ 상점", "Room_Shop");
        GameObject encounter = MakeIconPrefab(paper, "/ 미지와의 조우", "Room_Encounter");

        //4. 랜덤 지도가 그려지는 Scroll View를 두루마리 종이 위로 옮기기
        ScrollRect scroll = mapNode.scrollRect;
        scroll.transform.SetParent(paper, false);
        scroll.transform.SetAsLastSibling();
        Stretch((RectTransform)scroll.transform, 60, 60, 70, 60);
        scroll.horizontal = false;
        Image scrollBg = scroll.GetComponent<Image>();
        if (scrollBg != null) scrollBg.enabled = false; //종이 그림을 가리지 않게
        if (scroll.horizontalScrollbar != null) scroll.horizontalScrollbar.gameObject.SetActive(false);
        if (scroll.verticalScrollbar != null) scroll.verticalScrollbar.gameObject.SetActive(false);
        scroll.horizontalScrollbar = null;
        scroll.verticalScrollbar = null;

        //5. 예전 지도 버튼(MapTest)은 지도 화면 뒤에 가려지니 앞으로 옮기기
        Transform mapButton = canvasTr.Find("MapTest");
        if (mapButton != null) mapButton.SetSiblingIndex(screen.GetSiblingIndex() + 1);

        //6. MapNode 설정
        SerializedObject so = new SerializedObject(mapNode);
        so.FindProperty("battlePrefab").objectReferenceValue = battle;
        so.FindProperty("shopPrefab").objectReferenceValue = shop;
        so.FindProperty("encounterPrefab").objectReferenceValue = encounter;
        so.FindProperty("generateOnStart").boolValue = true;
        so.FindProperty("spacingX").floatValue = 150f;
        so.FindProperty("spacingY").floatValue = 130f;
        so.FindProperty("lineColor").colorValue = new Color(0.42f, 0.27f, 0.15f, 0.8f); //종이에 어울리는 갈색
        so.FindProperty("lineWidth").floatValue = 4f;
        so.ApplyModifiedProperties();

        EditorSceneManager.MarkSceneDirty(mapNode.gameObject.scene);
        Debug.Log("[Spellbound] 지도 화면 세팅 완료. Ctrl+S로 씬을 저장하고 Play 해 보세요.");
    }

    //Figma 장면 아이콘 하나를 복사해서 지도 칸 프리팹으로 저장
    static GameObject MakeIconPrefab(Transform paper, string nameEndsWith, string prefabName)
    {
        Transform source = null;
        foreach (Transform child in paper)
        {
            if (child.name.StartsWith("장면 ") && child.name.EndsWith(nameEndsWith)) { source = child; break; }
        }
        if (source == null)
        {
            Debug.LogWarning($"[Spellbound] '{nameEndsWith}' 장면 아이콘을 찾지 못했어요.");
            return null;
        }

        GameObject copy = Object.Instantiate(source.gameObject);
        copy.name = prefabName;
        copy.SetActive(true);

        //MapNode가 가운데 기준으로 위치를 정하므로 가운데 앵커, 크기 96
        RectTransform rt = (RectTransform)copy.transform;
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.sizeDelta = new Vector2(96f, 96f);
        rt.localScale = Vector3.one;

        //안쪽 아이콘 그림이 칸 크기를 따라가고, 클릭을 받을 수 있게
        foreach (Transform child in copy.transform)
        {
            Stretch((RectTransform)child);
            Graphic g = child.GetComponent<Graphic>();
            if (g != null) g.raycastTarget = true;
        }

        string path = $"{MapIconFolder}/{prefabName}.prefab";
        GameObject prefab = PrefabUtility.SaveAsPrefabAsset(copy, path);
        Object.DestroyImmediate(copy);
        return prefab;
    }

    // ───────────────────────── 도우미 ─────────────────────────

    //씬 전체에서 이름이 정확히 같은 오브젝트 찾기 (꺼져 있어도 찾음. 이름에 / 가 있어서 transform.Find는 못 씀)
    static Transform FindInScene(string name)
    {
        foreach (Transform t in Object.FindObjectsByType<Transform>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (t.name == name && t.gameObject.scene.IsValid()) return t;
        }
        return null;
    }

    //root 아래(자손 전체)에서 이름이 정확히 같은 첫 오브젝트 찾기
    static Transform Find(Transform root, string name)
    {
        if (root == null) return null;
        foreach (Transform t in root.GetComponentsInChildren<Transform>(true))
        {
            if (t.name == name) return t;
        }
        return null;
    }

    static List<Transform> ChildrenStartingWith(Transform parent, string prefix)
    {
        var list = new List<Transform>();
        if (parent == null) return list;
        foreach (Transform child in parent)
        {
            if (child.name.StartsWith(prefix)) list.Add(child);
        }
        return list;
    }

    static TextMeshProUGUI TextIn(Transform root, string name)
    {
        Transform t = Find(root, name);
        return t != null ? t.GetComponent<TextMeshProUGUI>() : null;
    }

    //상단 바의 골드 표찰에서 숫자 글자 찾기 ("골드" 라벨이 아닌 쪽)
    static TextMeshProUGUI GoldNumberText(Transform screen)
    {
        Transform plate = Find(screen, "극장 UI / 골드 표찰");
        if (plate == null) return null;
        foreach (TextMeshProUGUI text in plate.GetComponentsInChildren<TextMeshProUGUI>(true))
        {
            if (text.name != "골드") return text;
        }
        return null;
    }

    static void SetArray(SerializedProperty prop, List<Object> values)
    {
        prop.arraySize = values.Count;
        for (int i = 0; i < values.Count; i++)
            prop.GetArrayElementAtIndex(i).objectReferenceValue = values[i];
    }

    static Button EnsureButton(Transform t)
    {
        Button button = t.GetComponent<Button>();
        if (button == null) button = Undo.AddComponent<Button>(t.gameObject);
        return button;
    }

    static void ClearClick(Transform t)
    {
        if (t == null) return;
        Button button = t.GetComponent<Button>();
        if (button == null) return;
        for (int i = button.onClick.GetPersistentEventCount() - 1; i >= 0; i--)
            UnityEventTools.RemovePersistentListener(button.onClick, i);
    }

    //버튼 On Click을 이 함수 하나로 맞추기 (예전 연결은 지움)
    static void SetClick(Transform t, UnityAction action)
    {
        if (t == null) return;
        Button button = EnsureButton(t);
        ClearClick(t);
        UnityEventTools.AddPersistentListener(button.onClick, action);
        EditorUtility.SetDirty(button);
    }

    static void SetIntClick(Transform t, UnityAction<int> action, int value)
    {
        if (t == null) return;
        Button button = EnsureButton(t);
        ClearClick(t);
        UnityEventTools.AddIntPersistentListener(button.onClick, action, value);
        EditorUtility.SetDirty(button);
    }

    static void Stretch(RectTransform rt, float left = 0, float right = 0, float top = 0, float bottom = 0)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
        rt.localScale = Vector3.one;
        rt.localRotation = Quaternion.identity;
    }
}
