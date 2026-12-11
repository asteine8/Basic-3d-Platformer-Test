using Unity.VisualScripting;
using UnityEngine;
using System.Collections.Generic;
using System.Collections;

#if UNITY_EDITOR
using UnityEditor;
#endif


[CreateAssetMenu(fileName = "Card Data", menuName = "CardGame/Card Data")]
public class CardData : ScriptableObject
{
    [field: SerializeField] public string cardName { get; private set; }
    [field: SerializeField] public Sprite cardImage { get; private set; }
    [field: SerializeField] public string cardDescription { get; private set; }
    [field: SerializeField] public string cardType { get; private set; }

#if UNITY_EDITOR
    [ContextMenu("Rename to name")]
    private void Rename()
    {
        this.name = cardName;
        var path = AssetDatabase.GetAssetPath(this);
        AssetDatabase.RenameAsset(path, cardName);
        AssetDatabase.SaveAssets();
        EditorUtility.SetDirty(this);
    }
#endif
}
