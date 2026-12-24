
using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;

public class GenerateBuildingWindows : EditorWindow
{
    [MenuItem("Tools/RUN IT/Generate Neon Building Windows")]
    public static void GenerateWindows()
    {
        int totalWindows = 0;

        for (int i = 1; i <= 8; i++)
        {
            string buildingName =
                "BackgroundBuilding_" + i.ToString("00");

            GameObject building =
                GameObject.Find(buildingName);

            if (building == null)
                continue;

            SpriteRenderer buildingRenderer =
                building.GetComponent<SpriteRenderer>();

            if (buildingRenderer == null ||
                buildingRenderer.sprite == null)
                continue;

            Transform oldWindows =
                building.transform.Find("BuildingWindows");

            if (oldWindows != null)
                DestroyImmediate(oldWindows.gameObject);

            GameObject windowParent =
                new GameObject("BuildingWindows");

            windowParent.transform.SetParent(
                building.transform, false);

            Sprite sprite = buildingRenderer.sprite;

            for (int row = 0; row < 6; row++)
            {
                for (int column = 0; column < 3; column++)
                {
                    GameObject window =
                        new GameObject("NeonWindow");

                    window.transform.SetParent(
                        windowParent.transform, false);

                    window.transform.localPosition =
                        new Vector3(
                            -0.3f + column * 0.3f,
                            -0.38f + row * 0.15f,
                            -0.1f
                        );

                    window.transform.localScale =
                        new Vector3(0.075f, 0.045f, 1f);

                    SpriteRenderer renderer =
                        window.AddComponent<SpriteRenderer>();

                    renderer.sprite = sprite;
                    renderer.sortingLayerID =
                        buildingRenderer.sortingLayerID;
                    renderer.sortingOrder =
                        buildingRenderer.sortingOrder + 1;

                    renderer.color =
                        (row + column + i) % 2 == 0
                        ? new Color32(255, 116, 62, 190)
                        : new Color32(66, 189, 235, 190);

                    totalWindows++;
                }
            }
        }

        EditorSceneManager.MarkSceneDirty(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene()
        );

        Debug.Log(
            "RUN IT: Generated " + totalWindows +
            " neon windows!"
        );

        EditorUtility.DisplayDialog(
            "RUN IT",
            "Neon windows generated successfully!",
            "Great!"
        );
    }
}
