using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class AvatarBoundsSetter : EditorWindow
{
    private struct SizePreset
    {
        public string label;
        public Vector3 size;

        public SizePreset(string label, Vector3 size)
        {
            this.label = label;
            this.size = size;
        }
    }

    private readonly SizePreset[] sizePresets = new[]
    {
        new SizePreset("小 (0.05)", new Vector3(0.05f, 0.05f, 0.05f)),
        new SizePreset("中 (0.5)", new Vector3(0.5f, 0.5f, 0.5f)),
        new SizePreset("大 (1.5)", new Vector3(1.5f, 1.5f, 1.5f))
    };

    private readonly string[] firstBoneCandidates = new[]
    {
        "Armature",
        "Root",
        "root",
        "Hips"
    };

    private readonly Vector3 boxCenter = Vector3.zero;

    private bool updateBounds = true;
    private Vector3 boxSize = new Vector3(0.05f, 0.05f, 0.05f);

    private bool updateRootBone = true;
    private bool autoDetectFirstBone = true;
    private Transform manualRootBone;

    [MenuItem("Tools/Avatar Bounds & RootBone Setter")]
    public static void ShowWindow()
    {
        GetWindow<AvatarBoundsSetter>("Bounds & RootBone");
    }

    private void OnGUI()
    {
        GUILayout.Label("Bounds & RootBone 一括設定ツール", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        updateBounds = EditorGUILayout.ToggleLeft("Bounds を変更する", updateBounds, EditorStyles.boldLabel);
        using (new EditorGUI.DisabledScope(!updateBounds))
        {
            EditorGUILayout.LabelField("Center", "(0, 0, 0) 固定");

            EditorGUILayout.LabelField("Size プリセット（クリックで切り替え）");
            EditorGUILayout.BeginHorizontal();
            foreach (var preset in sizePresets)
            {
                if (GUILayout.Button(preset.label, GUILayout.Height(24)))
                {
                    boxSize = preset.size;
                }
            }
            EditorGUILayout.EndHorizontal();

            EditorGUILayout.Space(4);
            boxSize = EditorGUILayout.Vector3Field("Size", boxSize);
        }

        EditorGUILayout.Space();

        updateRootBone = EditorGUILayout.ToggleLeft("RootBone を変更する", updateRootBone, EditorStyles.boldLabel);
        using (new EditorGUI.DisabledScope(!updateRootBone))
        {
            autoDetectFirstBone = EditorGUILayout.Toggle("先頭ボーンを自動検知 (Armature/Root等)", autoDetectFirstBone);

            if (!autoDetectFirstBone)
            {
                manualRootBone = (Transform)EditorGUILayout.ObjectField("手動指定 RootBone", manualRootBone, typeof(Transform), true);
            }
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("選択中オブジェクトに一括適用", GUILayout.Height(34)))
        {
            ApplyToSelected();
        }
    }

    private void ApplyToSelected()
    {
        if (Selection.gameObjects == null || Selection.gameObjects.Length == 0)
        {
            EditorUtility.DisplayDialog("通知", "ヒエラルキーで対象オブジェクトを選択してください。", "OK");
            return;
        }

        Bounds targetBounds = new Bounds(boxCenter, boxSize);
        int smrCount = 0;

        foreach (GameObject root in Selection.gameObjects)
        {
            if (root == null) continue;

            SkinnedMeshRenderer[] renderers = root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
            Transform autoRootBone = autoDetectFirstBone ? FindFirstBone(root.transform, renderers) : null;

            foreach (SkinnedMeshRenderer smr in renderers)
            {
                if (smr == null) continue;

                Transform resolvedRootBone = autoDetectFirstBone ? autoRootBone : manualRootBone;

                Undo.RecordObject(smr, "Set Bounds and RootBone");

                if (updateBounds)
                {
                    smr.localBounds = targetBounds;
                }

                if (updateRootBone && resolvedRootBone != null)
                {
                    smr.rootBone = resolvedRootBone;
                }

                EditorUtility.SetDirty(smr);
                smrCount++;
            }
        }

        Debug.Log($"[Bounds & RootBone Setter] {smrCount} 個の SkinnedMeshRenderer を更新しました（Center: {boxCenter}, Size: {boxSize}）。");
    }

    private Transform FindFirstBone(Transform rootTransform, SkinnedMeshRenderer[] renderers)
    {
        foreach (string candidate in firstBoneCandidates)
        {
            Transform found = FindChildByName(rootTransform, candidate);
            if (found != null)
            {
                return found;
            }
        }

        Transform shallowestBone = null;
        int minDepth = int.MaxValue;
        HashSet<Transform> visited = new HashSet<Transform>();

        foreach (var smr in renderers)
        {
            if (smr == null || smr.bones == null) continue;
            foreach (var bone in smr.bones)
            {
                if (bone == null || !visited.Add(bone)) continue;
                int depth = GetDepth(rootTransform, bone);
                if (depth >= 0 && depth < minDepth)
                {
                    minDepth = depth;
                    shallowestBone = bone;
                }
            }
        }

        if (shallowestBone != null)
        {
            return shallowestBone;
        }

        foreach (Transform child in rootTransform.GetComponentsInChildren<Transform>(true))
        {
            if (child != rootTransform)
            {
                return child;
            }
        }

        return null;
    }

    private static Transform FindChildByName(Transform parent, string targetName)
    {
        foreach (Transform child in parent.GetComponentsInChildren<Transform>(true))
        {
            if (child.name == targetName)
            {
                return child;
            }
        }
        return null;
    }

    private static int GetDepth(Transform root, Transform target)
    {
        int depth = 0;
        Transform current = target;
        while (current != null && current != root)
        {
            depth++;
            current = current.parent;
        }
        return current == root ? depth : -1;
    }
}
