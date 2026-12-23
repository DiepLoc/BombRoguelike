#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using static UnityEditor.Progress;

// example for Editor Script
public class ItemMigration
{
    [MenuItem("MyTools/Migration/Item Damage")]
    public static void Migrate()
    {
        string[] guids = AssetDatabase.FindAssets("t:PowerUpConfig");

        foreach (string guid in guids)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);

            PowerUpConfig item = AssetDatabase.LoadAssetAtPath<PowerUpConfig>(path);

            Debug.Log($"powerUp: {item.Sprite}");

            //EditorUtility.SetDirty(item);
        }

        //AssetDatabase.SaveAssets();

        Debug.Log("Item migration completed!");
    }
}
#endif
