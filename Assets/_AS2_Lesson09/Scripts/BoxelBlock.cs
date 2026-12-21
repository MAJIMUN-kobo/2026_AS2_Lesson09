using TMPro;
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
    private int _hitPoint;          // 耐久値
    private int _hitPointMax;       // 最大耐久値
    private Vector3 _mapIndex;      // マップデータの座標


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
    /// マップデータの位置を設定
    /// </summary>
    /// <param name="mapIndex"></param>
    public void SetMapIndex(Vector3 mapIndex)
    {
        _mapIndex = mapIndex;
    }


    public Vector3 GetMapIndex()
    {
        return _mapIndex;
    }


    /// <summary>
    /// 耐久値を減らす処理
    /// </summary>
    public void OnDamage(int damage, System.Action callback)
    {
        _hitPoint -= damage;
        if(_hitPoint <= 0)
        {   // 耐久値が 0 以下でブロック破壊
            OnBreak();

            // 耐久値を固定
            _hitPoint = 0;

            // コールバック（お願い）を実行
            callback();
        }
    }

    /// <summary>
    /// 壊れる処理
    /// </summary>
    public void OnBreak()
    {
        Destroy(gameObject);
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
                _hitPointMax = 999;
                _hitPoint = _hitPointMax;

                break;

            case 1:         // 「土」ブロック
                mat.color = Color.saddleBrown;
                _hitPointMax = 3;
                _hitPoint = _hitPointMax;

                break;

            case 2:         // 「石」ブロック
                mat.color = Color.gray;
                _hitPointMax = 10;
                _hitPoint = _hitPointMax;

                break;
        }
    }
}
