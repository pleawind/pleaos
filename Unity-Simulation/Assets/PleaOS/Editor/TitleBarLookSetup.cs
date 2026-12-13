using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

namespace PleaOS.Editor
{
    /// <summary>
    /// Tools > PleaOS > Add Title Bar Looks: gives every title bar in the open scenes its
    /// <see cref="TitleBarLook"/> with the layers it fades (2026-12-13). Bars that already have one are left alone, so
    /// it can be run again after adding a window. Buttons are matched to their focused sprite here, once, by the
    /// sprite they use: blue to the brighter blue, red to the truer red; the grey (cannot close) one gets none.
    /// </summary>
    static class TitleBarLookSetup
    {
        const string Art = "Assets/PleaOS/Art/";

        [MenuItem("Tools/PleaOS/Add Title Bar Looks")]
        static void AddAll()
        {
            var focused = new Dictionary<Sprite, Sprite>
            {
                { Load("Window/Button_Blue.png"), Load("Window/Button_BlueActive.png") },
                { Load("Window/Button_Close.png"), Load("Window/Button_CloseActive.png") },
            };
            var taskbar = Load("Taskbar/Taskbar.png");
            int added = 0;

            for (int i = 0; i < UnityEngine.SceneManagement.SceneManager.sceneCount; i++)
            {
                var scene = UnityEngine.SceneManagement.SceneManager.GetSceneAt(i);
                if (!scene.isLoaded) continue;
                int before = added;
                foreach (var root in scene.GetRootGameObjects())
                    foreach (var window in root.GetComponentsInChildren<Window>(true))
                        added += Add(window, focused, taskbar) ? 1 : 0;
                if (added > before) EditorSceneManager.MarkSceneDirty(scene);
            }

            Debug.Log($"[PleaOS] Title bar looks added: {added}.");
        }

        static bool Add(Window window, Dictionary<Sprite, Sprite> focused, Sprite taskbar)
        {
            Transform bar = null;
            foreach (Transform child in window.transform)
                if (child.GetComponent<Image>() != null && child.name.Contains("Title")) { bar = child; break; }
            if (bar == null || bar.GetComponent<TitleBarLook>() != null) return false;

            var look = Undo.AddComponent<TitleBarLook>(bar.gameObject);
            var so = new SerializedObject(look);
            so.FindProperty("barFill").objectReferenceValue = Fill(bar, taskbar);

            var buttons = so.FindProperty("buttons");
            buttons.arraySize = 0;
            foreach (Transform child in bar)
            {
                var image = child.GetComponent<Image>();
                if (image == null || child.GetComponent<Button>() == null) continue;
                if (image.sprite == null || !focused.TryGetValue(image.sprite, out var sprite) || sprite == null) continue;
                int at = buttons.arraySize++;
                var entry = buttons.GetArrayElementAtIndex(at);
                entry.FindPropertyRelative("fill").objectReferenceValue = Fill(child, sprite);
                entry.FindPropertyRelative("follow").objectReferenceValue = image;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            return true;
        }

        // The layer: its parent's first child, filling it, see-through, not catching clicks.
        static Image Fill(Transform parent, Sprite sprite)
        {
            var go = new GameObject("FocusFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            Undo.RegisterCreatedObjectUndo(go, "Title bar look");
            go.layer = parent.gameObject.layer;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.SetAsFirstSibling();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = rt.offsetMax = Vector2.zero;
            var image = go.GetComponent<Image>();
            image.sprite = sprite;
            image.raycastTarget = false;
            image.color = new Color(1f, 1f, 1f, 0f);
            return image;
        }

        static Sprite Load(string path) => AssetDatabase.LoadAssetAtPath<Sprite>(Art + path);
    }
}
