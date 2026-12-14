using UnityEngine;
using UnityEngine.InputSystem;

public class DroneCamera : MonoBehaviour
{
    [Header("* * * カメラ設定 * * *")]
    [SerializeField] private Camera _camera;
    [SerializeField] private bool _tiltInvart;
    [SerializeField] private bool _panInvart;
    [SerializeField] private float _tiltMin = -60;
    [SerializeField] private float _tiltMax = 60;

    [Header("* * * 操作設定 * * *")]
    [SerializeField] private float _moveSpeed = 3f;
    [SerializeField] private float _lookIntensity = 2f;


    private Vector3 _inputValueMove;
    private Vector3 _inputValueElevator;
    private Vector3 _inputValueLookAxis;
    private Vector3 _angles;


    void Start()
    {
        CursorLock(true);
    }


    void Update()
    {
        Movement();
        Looking();
    }


    /// <summary>
    /// 移動処理
    /// </summary>
    public void Movement()
    {
        var velocity = (_inputValueMove + _inputValueElevator).normalized * _moveSpeed;
        transform.Translate(velocity * Time.deltaTime);
    }


    /// <summary>
    /// 見渡す処理
    /// </summary>
    public void Looking()
    {
        _angles += _inputValueLookAxis * _lookIntensity * Time.deltaTime;

        // 制限
        _angles.x = Mathf.Clamp(_angles.x, _tiltMin, _tiltMax);

        transform.eulerAngles = _angles;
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


    private void CursorLock(bool locked)
    {
        if(locked)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
        else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }


    #region --- Input Action ---

    public void OnMove(InputValue value)
    {
        var input = value.Get<Vector2>();
        _inputValueMove = new Vector3(input.x, 0, input.y);
    }


    public void OnElevator(InputValue value)
    {
        var input = value.Get<float>();
        _inputValueElevator = new Vector3(0, input, 0);
    }


    public void OnLook(InputValue value)
    {
        var input = value.Get<Vector2>();
        _inputValueLookAxis = new Vector3(input.y * (_tiltInvart?-1:1), input.x * (_panInvart?-1:1), 0);
        
    }

    #endregion
}
