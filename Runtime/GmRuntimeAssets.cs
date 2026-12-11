using UnityEngine;
using UnityEngine.UIElements;

namespace UniGM
{
    /// <summary>
    /// GM 运行时资源入口。不放在 Resources 里，避免无条件打进包体；
    /// 编辑器下走 AssetDatabase，真机构建由 Preloaded Assets 拉进依赖。
    /// </summary>
    public sealed class GmRuntimeAssets : ScriptableObject
    {
        /// <summary>
        /// 以 Package 方式导入时的路径。目录被挪到 Assets/Plugins 等位置时不依赖它。
        /// </summary>
        public const string AssetPath = "Packages/org.avalon712.gm/Runtime/Content/GmRuntimeAssets.asset";

        /// <summary>
        /// GmRuntimeAssets.asset 的 GUID，写在同名 .meta 里。随文件移动，不随导入位置变化。
        /// </summary>
        public const string AssetGuid = "6d1a9c4e7b2f4850a3e8d5c1f0b7a2e9";

        [SerializeField]
        private PanelSettings panelSettings;

        [SerializeField]
        private Texture2D iconInfo;

        [SerializeField]
        private Texture2D iconWarning;

        [SerializeField]
        private Texture2D iconError;

        [SerializeField]
        private Texture2D iconClear;

        [SerializeField]
        private Texture2D iconResizeAll;

        [SerializeField]
        private Texture2D iconResizeVertical;

        [SerializeField]
        private Texture2D iconResizeHorizontal;

        [SerializeField]
        private Texture2D iconHide;

        public PanelSettings PanelSettings
        {
            get { return panelSettings; }
        }

        public Texture2D IconInfo
        {
            get { return iconInfo; }
        }

        public Texture2D IconWarning
        {
            get { return iconWarning; }
        }

        public Texture2D IconError
        {
            get { return iconError; }
        }

        public Texture2D IconClear
        {
            get { return iconClear; }
        }

        public Texture2D IconResizeAll
        {
            get { return iconResizeAll; }
        }

        public Texture2D IconResizeVertical
        {
            get { return iconResizeVertical; }
        }

        public Texture2D IconResizeHorizontal
        {
            get { return iconResizeHorizontal; }
        }

        public Texture2D IconHide
        {
            get { return iconHide; }
        }

        public static GmRuntimeAssets Load()
        {
            GmRuntimeAssets[] loaded = Resources.FindObjectsOfTypeAll<GmRuntimeAssets>();
            for (int i = 0; i < loaded.Length; i++)
            {
                GmRuntimeAssets entry = loaded[i];
                if (entry != null && entry.panelSettings != null)
                    return entry;
            }

#if UNITY_EDITOR
            return UnityEditor.AssetDatabase.LoadAssetAtPath<GmRuntimeAssets>(EditorAssetPath());
#else
            return loaded.Length > 0 ? loaded[0] : null;
#endif
        }

#if UNITY_EDITOR
        /// <summary>
        /// 按 GUID 定位目录资源，因此 Package 与 Assets/Plugins 都能找到。
        /// GUID 对不上时再按类型搜索，最后才退回 Package 路径。
        /// </summary>
        public static string EditorAssetPath()
        {
            string byGuid = UnityEditor.AssetDatabase.GUIDToAssetPath(AssetGuid);
            if (!string.IsNullOrEmpty(byGuid))
                return byGuid;

            string[] found = UnityEditor.AssetDatabase.FindAssets("t:GmRuntimeAssets");
            for (int i = 0; i < found.Length; i++)
            {
                string path = UnityEditor.AssetDatabase.GUIDToAssetPath(found[i]);
                if (!string.IsNullOrEmpty(path))
                    return path;
            }

            return AssetPath;
        }
#endif

        public static PanelSettings LoadPanelSettings()
        {
            GmRuntimeAssets asset = Load();
            return asset != null ? asset.panelSettings : null;
        }
    }
}
