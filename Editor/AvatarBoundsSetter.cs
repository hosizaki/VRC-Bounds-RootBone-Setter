using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class AvatarBoundsSetter : EditorWindow
{
    private Vector3 boundsCenter = Vector3.zero;
    private Vector3 boundsSize = new Vector3(1.5f, 1.5f, 1.5f);

    private bool applyBounds = true;
    private bool keepCurrentRootBone = true;
    private Transform customRootBone;

    private Vector2 scrollPos;

    private static readonly (string label, Vector3 size)[] SizePresets =
    {
        ("Small (0.5m)", new Vector3(0.5f, 0.5f, 0.5f)),
        ("Medium (1.5m)", new Vector3(1.5f, 1.5f, 1.5f)),
        ("Large (2.5m)", new Vector3(2.5f, 2.5f, 2.5f)),
        ("Wide (3.0m)", new Vector3(3.0f, 3.0f, 3.0f)),
    };

    [MenuItem("Hosizaki_Tools/Avatar Bounds & RootBone Setter")]
    public static void ShowWindow()
    {
        var window = GetWindow<AvatarBoundsSetter>("Bounds & RootBone Setter");
        window.minSize = new Vector2(340, 380);
    }

    private void OnGUI()
    {
        scrollPos = EditorGUILayout.BeginScrollView(scrollPos);

        EditorGUILayout.LabelField("Avatar Bounds & RootBone Setter", EditorStyles.boldLabel);
        EditorGUILayout.Space(6);

        DrawSelectionSummary();
        EditorGUILayout.Space(8);

        DrawBoundsSection();
        EditorGUILayout.Space(8);

        DrawRootBoneSection();
        EditorGUILayout.Space(12);

        DrawApplyButton();

        EditorGUILayout.EndScrollView();
    }

    private void OnSelectionChange()
    {
        Repaint();
    }

    private void DrawSelectionSummary()
    {
        List<SkinnedMeshRenderer> renderers = GetSelectedSkinnedMeshRenderers();

        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("Target SkinnedMeshRenderers", EditorStyles.boldLabel);
        EditorGUILayout.LabelField($"Selected Count: {renderers.Count}");

        if (renderers.Count == 0)
        {
            EditorGUILayout.HelpBox(
                "Hierarchy または Project で SkinnedMeshRenderer を持つオブジェクトを選択してください。",
                MessageType.Info
            );
        }
        else
        {
            int previewLimit = Mathf.Min(renderers.Count, 5);
            for (int i = 0; i < previewLimit; i++)
            {
                EditorGUILayout.LabelField($"  • {renderers[i].name}", EditorStyles.miniLabel);
            }
            if (renderers.Count > previewLimit)
            {
                EditorGUILayout.LabelField($"  ... 他 {renderers.Count - previewLimit} 件", EditorStyles.miniLabel);
            }
        }

        EditorGUILayout.EndVertical();
    }

    private void DrawBoundsSection()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        applyBounds = EditorGUILayout.ToggleLeft("Apply Local Bounds", applyBounds, EditorStyles.boldLabel);

        using (new EditorGUI.DisabledScope(!applyBounds))
        {
            EditorGUILayout.Space(4);

            EditorGUILayout.BeginHorizontal();
            boundsCenter = EditorGUILayout.Vector3Field("Center", boundsCenter);
            if (GUILayout.Button("Reset (0)", GUILayout.Width(72)))
            {
                boundsCenter = Vector3.zero;
                GUI.FocusControl(null);
            }
            EditorGUILayout.EndHorizontal();

            boundsSize = EditorGUILayout.Vector3Field("Extents / Size", boundsSize);

            EditorGUILayout.Space(4);
            EditorGUILayout.LabelField("Size Presets", EditorStyles.miniBoldLabel);

            EditorGUILayout.BeginHorizontal();
            for (int i = 0; i < 2; i++)
            {
                if (GUILayout.Button(SizePresets[i].label))
                {
                    boundsSize = SizePresets[i].size;
                    GUI.FocusControl(null);
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.BeginHorizontal();
            for (int i = 2; i < SizePresets.Length; i++)
            {
                if (GUILayout.Button(SizePresets[i].label))
                {
                    boundsSize = SizePresets[i].size;
                    GUI.FocusControl(null);
                }
            }
            EditorGUILayout.EndHorizontal();
        }

        EditorGUILayout.EndVertical();
    }

    private void DrawRootBoneSection()
    {
        EditorGUILayout.BeginVertical(EditorStyles.helpBox);
        EditorGUILayout.LabelField("RootBone Settings", EditorStyles.boldLabel);
        EditorGUILayout.Space(4);

        keepCurrentRootBone = EditorGUILayout.ToggleLeft(
            "Keep Existing RootBone (変更しない)",
            keepCurrentRootBone
        );

        using (new EditorGUI.DisabledScope(keepCurrentRootBone))
        {
            EditorGUILayout.Space(4);
            customRootBone = (Transform)EditorGUILayout.ObjectField(
                "Target RootBone",
                customRootBone,
                typeof(Transform),
                true
            );

            if (!keepCurrentRootBone && customRootBone == null)
            {
                EditorGUILayout.HelpBox(
                    "変更を有効にする場合は、当てはめたい Bone (Transform) をドラッグ＆ドロップしてください。",
                    MessageType.Warning
                );
            }
        }

        EditorGUILayout.EndVertical();
    }

    private void DrawApplyButton()
    {
        List<SkinnedMeshRenderer> renderers = GetSelectedSkinnedMeshRenderers();
        bool canApplyRootBone = keepCurrentRootBone || customRootBone != null;
        bool hasAnyAction = applyBounds || !keepCurrentRootBone;
        bool isReady = renderers.Count > 0 && canApplyRootBone && hasAnyAction;

        using (new EditorGUI.DisabledScope(!isReady))
        {
            if (GUILayout.Button("Apply to Selected", GUILayout.Height(34)))
            {
                ApplyToRenderers(renderers);
            }
        }
    }

    private List<SkinnedMeshRenderer> GetSelectedSkinnedMeshRenderers()
    {
        var result = new List<SkinnedMeshRenderer>();
        var seen = new HashSet<SkinnedMeshRenderer>();

        foreach (GameObject obj in Selection.gameObjects)
        {
            if (obj == null) continue;

            SkinnedMeshRenderer[] found = obj.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            foreach (SkinnedMeshRenderer smr in found)
            {
                if (smr != null && seen.Add(smr))
                {
                    result.Add(smr);
                }
            }
        }

        return result;
    }

    private void ApplyToRenderers(List<SkinnedMeshRenderer> renderers)
    {
        if (renderers.Count == 0) return;

        Undo.RecordObjects(renderers.ToArray(), "Apply Avatar Bounds & RootBone");

        int updatedCount = 0;

        foreach (SkinnedMeshRenderer smr in renderers)
        {
            if (smr == null) continue;

            if (applyBounds)
            {
                smr.localBounds = new Bounds(boundsCenter, boundsSize);
            }

            if (!keepCurrentRootBone && customRootBone != null)
            {
                smr.rootBone = customRootBone;
            }

            EditorUtility.SetDirty(smr);
            updatedCount++;
        }

        Debug.Log($"[AvatarBoundsSetter] {updatedCount} 件の SkinnedMeshRenderer に設定を適用しました。");
    }
}
