using UnityEngine;

/// <summary>
/// ブロッククラス
/// ---------------------------------------
/// 
/// </summary>
public class BoxelBlock : MonoBehaviour
{
    // ------ Field ------- //
    private int _blockType;         // ブロックの属性


    void Start()
    {
        
    }


    void Update()
    {
        
    }


    /// <summary>
    /// ブロックの属性を設定
    /// </summary>
    public void SetBlockType(int blockType)
    {
        _blockType = blockType;
    }


    /// <summary>
    /// ブロックの見た目の書き換え
    /// </summary>
    public void SetBlockMaterial()
    {
        // 自身のマテリアル情報を取得
        Material mat = GetComponent<Renderer>().material;

        switch(_blockType)
        {
            case 0:         // 「空気」ブロック
                mat.color = Color.white;

                break;

            case 1:         // 「土」ブロック
                mat.color = Color.saddleBrown;

                break;

            case 2:         // 「石」ブロック
                mat.color = Color.gray;

                break;
        }
    }
}
