using UnityEngine;

/// <summary>
/// ボクセルワールドの生成
/// ----------------------------------------
/// - ボクセル配列の管理
/// - ワールド生成
/// </summary>
public class BoxelGenerator : MonoBehaviour
{
    // ------ Field ------
    [Header("* * * サンドボックス設定 * * *")]
    [SerializeField] private GameObject _sandBlock;                     // 配置するブロック
    [SerializeField] private Vector3 _worldSize = new Vector3(9, 9, 9); // ワールドの大きさ

    private Vector3[] _mapDirection = new Vector3[]
    {
        new Vector3(1, 0, 0),   // 右
        new Vector3(-1, 0, 0),  // 左
        new Vector3(0, 1, 0),   // 上
        new Vector3(0, -1, 0),  // 下
        new Vector3(0, 0, 1),   // 前
        new Vector3(0, 0, -1),  // 後
    };

    private GameObject[,,] _blocks;       // ブロックの管理配列

    // マップデータ
    private int[,,] blockMapData =
    {
        {
            { 0, 0, 0, 0, 0, 0, 0, 0, 0 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 }
        },
        {
            { 0, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 2, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 2, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 2, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 2, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 2, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 2, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 2, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 2, 1, 1, 1, 1, 1, 1, 1, 1 }
        },
        {
            { 0, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 }
        },
        {
            { 0, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 }
        },
        {
            { 0, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 }
        },
        {
            { 0, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 }
        },
        {
            { 0, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 }
        },
        {
            { 0, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 }
        },
        {
            { 0, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 },
            { 1, 1, 1, 1, 1, 1, 1, 1, 1 }
        }
    };


    void Start()
    {
        // ワールド生成
        GenerateWorld();
    }


    void Update()
    {
        
    }


    /// <summary>
    /// ワールド生成
    /// </summary>
    public void GenerateWorld()
    {
        string blockMapLog = "=== ブロックマップ ===\n";

        blockMapData = new int[(int)_worldSize.x, (int)_worldSize.y, (int)_worldSize.z];
        _blocks = new GameObject[(int)_worldSize.x, (int)_worldSize.y, (int)_worldSize.z];

        for (int x = 0; x < _worldSize.x; x++)
        {
            for (int y = 0; y < _worldSize.y; y++)
            {
                for (int z = 0; z < _worldSize.z; z++)
                {
                    blockMapLog += $"[ {blockMapData[x, y, z]} ]";

                    // ☆　配列の形を決める
                    if(y > _worldSize.y / 2)
                    {
                        blockMapData[x, y, z] = 1;
                    }
                    else
                    {
                        blockMapData[x, y, z] = Random.Range(1, 3);
                    }

                    // ブロックを生成
                    GameObject block = Instantiate(_sandBlock, new Vector3(x, y, z), Quaternion.identity);

                    // ブロックの情報を取得/変更
                    BoxelBlock BoxInfo = block.GetComponent<BoxelBlock>();
                    if (BoxInfo == null) return;    // BoxelBlockがない場合は強制終了

                    BoxInfo.SetBlockType(blockMapData[x, y, z]);
                    BoxInfo.SetBlockMaterial();
                    BoxInfo.SetMapIndex(new Vector3(x, y, z));

                    // 作ったブロックを管理配列に保存
                    _blocks[x, y, z] = block;
                }
            }
        }

        // デバッグ用のログ
        Debug.Log(blockMapLog);
    }


    /// <summary>
    /// 破壊処理
    /// </summary>
    public void BlockBreak(Vector3 pos)
    {
        // === 6方向の座標をチェック
        for(int i = 0; i < _mapDirection.Length; i++)
        {
            int nx = (int)(pos.x + _mapDirection[i].x);
            int ny = (int)(pos.y + _mapDirection[i].y);
            int nz = (int)(pos.z + _mapDirection[i].z);

            // IndexOutOfRenge対策
            if (nx >= _mapDirection.GetLength(0) || nx < 0) return;
            if (ny >= _mapDirection.GetLength(1) || ny < 0) return;
            if (nz >= _mapDirection.GetLength(2) || nz < 0) return;

            GameObject block = _blocks[nx, ny, nz];
            if( block != null)
            {   // ブロックがある場合は、影響を与える
                BoxelBlock bb = block.GetComponent<BoxelBlock>();
                bb.OnDamage(1, null);
            }
        }
    }
}
