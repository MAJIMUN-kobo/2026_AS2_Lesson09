using UnityEngine;
using UnityEngine.InputSystem;

public class DroneCamera : MonoBehaviour
{
    [Header("* * * カメラ設定 * * *")]
    [SerializeField] private Camera _camera;

    void Start()
    {
        
    }


    void Update()
    {
        if(Keyboard.current.leftShiftKey.isPressed)
        {
            transform.Translate(0,-3 * Time.deltaTime, 0);
        }
        if(Keyboard.current.spaceKey.isPressed)
        {
            transform.Translate(0, 3 * Time.deltaTime, 0);
        }

        Vector2 mouseAxis = Mouse.current.delta.value;
        Vector3 angles = transform.eulerAngles;
        angles.x += -mouseAxis.y * Time.deltaTime;
        angles.y += mouseAxis.x * Time.deltaTime;
        transform.eulerAngles = angles;
    }



    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();

        transform.Translate(input.x, 0, input.y);
    }


    /// <summary>
    /// カメラの中心に捉えているブロックの情報を取得する
    /// </summary>
    /// <returns></returns>
    public BoxelBlock GetBlockLookAt()
    {
        // ☆ レイキャストを使った判定
        var rayOrigin = _camera.transform.position;     // レイの生成座標
        var rayDirection = _camera.transform.forward;   // レイの向き
        var rayDistance = 10f;                          // レイの長さ

        BoxelBlock getBlock = null;     // 取得したブロック情報


        Debug.Log($"ブロック情報 = { getBlock.name }");

        // 取得できてなければ null を返却
        return null;
    }
}
