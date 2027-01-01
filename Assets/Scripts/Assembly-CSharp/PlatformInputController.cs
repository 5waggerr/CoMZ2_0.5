using CoMZ2;
using UnityEngine;

public class PlatformInputController : MonoBehaviour
{
    private CharacterMotor motor;

    public bool is_mobile;

    // 0xb13c0
    private float sensitivity_fire = 1f;

    public float rotationX;

    public float rotationY;

    private float moveX;

    private float moveY;

    private bool is_primary_fire;

    private bool is_secondary_fire;

    private bool is_move;

    public GameObject move_joy;

    public GameObject shoot_joy;

    public GameObject deputy_joy;

    public TUIEventRect move_event_rect;

    public TUIEventRect fire_event_rect;

    [Header("Pause")]
    public GamePausePanelController pause_panel;

    [Header("Cursor")]
    public bool lockCursorDuringGameplay = true;
    public CursorLockMode gameplayLockMode = CursorLockMode.Locked;
    public bool hideCursorDuringGameplay = false;

    private bool wasPausePanelOpen;
    private int shootingTouchFingerId = -1;

    private Vector2 lastFireTouch = new Vector2(0f, 0f);

    public CharacterMotor Motor
    {
        // 0xb1498
        get
        {
            return motor;
        }
        // 0xb14cc
        set
        {
            motor = value;
        }
    }

    public bool PrimaryFire
    {
        // 0xb1508
        get
        {
            return is_primary_fire;
        }
    }

    public bool SecondaryFire
    {
        // 0xb153c
        get
        {
            return is_secondary_fire;
        }
    }

    public bool Fire
    {
        // 0xb1570
        get
        {
            if (is_primary_fire || is_secondary_fire)
            {
                return true;
            }
            return false;
        }
    }

    public bool Moving
    {
        // 0xb15cc
        get
        {
            return is_move;
        }
    }

    public float SensitivityVal
    {
        // 0xb1600
        get
        {
            if (is_mobile)
            {
                return 1f * GameData.Instance.sensitivity_ratio;
            }
#if UNITY_IOS && !UNITY_EDITOR
			return 50f * GameData.Instance.sensitivity_ratio;
#else
            return 0.5f * GameData.Instance.sensitivity_ratio;
#endif
        }
    }

    // 0xb16b0
    private void Start()
    {
        GameSceneController.Instance.input_controller = this;
        if (Application.platform == RuntimePlatform.IPhonePlayer || Application.platform == RuntimePlatform.Android)
        {
            is_mobile = true;
        }
        if (pause_panel == null)
        {
            pause_panel = FindObjectOfType<GamePausePanelController>(true);
        }
        fire_event_rect.on_touch_event = OnFireEvent;

        wasPausePanelOpen = IsPausePanelOpen();
        ApplyCursorState(paused: wasPausePanelOpen);
    }

    // 0xb1768
    private void OnDestroy()
    {
        fire_event_rect.on_touch_event = null;
    }

    // 0xb17a4
    private void Update()
    {
#if UNITY_EDITOR
        KeyCode pauseKey = KeyCode.Tab;
#else
		KeyCode pauseKey = KeyCode.Escape;
#endif
        if (Input.GetKeyDown(pauseKey))
        {
            TogglePausePanel();
        }

        bool isPaused = IsPausePanelOpen();
        if (isPaused != wasPausePanelOpen)
        {
            wasPausePanelOpen = isPaused;
            ApplyCursorState(paused: isPaused);
            if (!isPaused && Time.timeScale == 0f)
            {
                Time.timeScale = 1f;
            }
        }

        if (motor == null || GameSceneController.Instance.GamePlayingState == PlayingState.CG)
        {
            return;
        }
        if (isPaused)
        {
            ClearGameplayInput();
            return;
        }
        if (GameSceneController.Instance.GamePlayingState == PlayingState.Lose || GameSceneController.Instance.GamePlayingState == PlayingState.Win)
        {
            motor.desiredMovementDirection = Vector3.zero;
            is_primary_fire = false;
            is_secondary_fire = false;
            GameSceneController.Instance.player_controller.CheckFireWeapon();
            return;
        }
        Vector3 zero = Vector3.zero;
        if (is_mobile)
        {
            zero = new Vector3(moveX, moveY, 0f);
        }
        else
        {
            zero = new Vector3(Input.GetAxis("Horizontal"), Input.GetAxis("Vertical"), 0f);
        }
        if (!GameSceneController.Instance.EnableControll())
        {
            zero = Vector3.zero;
        }
        if (zero.magnitude > 1f)
        {
            zero = zero.normalized;
        }
        zero = zero.normalized * Mathf.Pow(zero.magnitude, 2f);
        zero = Camera.main.transform.rotation * zero;
        Quaternion quaternion = Quaternion.FromToRotation(Camera.main.transform.forward * -1f, base.transform.up);
        zero = quaternion * zero;
        zero = Quaternion.Inverse(base.transform.rotation) * zero;
        if (!is_mobile)
        {
            if (Fire)
            {
                rotationX = Input.GetAxis("Mouse X") * SensitivityVal * sensitivity_fire;
                rotationY = Input.GetAxis("Mouse Y") * SensitivityVal * sensitivity_fire;
            }
            else
            {
                rotationX = Input.GetAxis("Mouse X") * SensitivityVal;
                rotationY = Input.GetAxis("Mouse Y") * SensitivityVal;
            }
        }
        if (motor != null)
        {
            motor.desiredMovementDirection = zero;
        }
        if (zero.sqrMagnitude > 0.0001f)
        {
            is_move = true;
        }
        else
        {
            is_move = false;
        }
        if (!is_mobile)
        {
            if (Input.GetButton("Fire1"))
            {
                is_primary_fire = true;
                is_secondary_fire = false;
            }
            else if (Input.GetButton("Fire2"))
            {
                is_primary_fire = false;
                is_secondary_fire = true;
            }
            else
            {
                is_primary_fire = false;
                is_secondary_fire = false;
            }
            GameSceneController.Instance.player_controller.CheckFireWeapon();
        }
        if (GameSceneController.Instance.player_controller.EnableWeaponUIProcess())
        {
            if (Input.GetButtonDown("SwitchGun"))
            {
                GameSceneController.Instance.player_controller.ChangeNextPrimaryWeapon();
            }
            if (Input.GetButtonDown("Reload") && GameSceneController.Instance.player_controller.EnableReload())
            {
                GameSceneController.Instance.player_controller.WeaponReload();
            }
        }
    }

    public void TogglePausePanel()
    {
        if (IsPausePanelOpen())
        {
            ResumeGame();
        }
        else
        {
            PauseGame();
        }
    }

    public void PauseGame()
    {
        if (pause_panel == null)
        {
            pause_panel = FindObjectOfType<GamePausePanelController>(true);
        }
        if (pause_panel == null)
        {
            return;
        }

        pause_panel.gameObject.SetActive(true);
        pause_panel.ResetButtonState();
        wasPausePanelOpen = true;
        ClearGameplayInput();
        Time.timeScale = 0f;
        ApplyCursorState(paused: true);
    }

    public void ResumeGame()
    {
        if (pause_panel == null)
        {
            pause_panel = FindObjectOfType<GamePausePanelController>(true);
        }
        if (pause_panel != null)
        {
            pause_panel.gameObject.SetActive(false);
        }

        wasPausePanelOpen = false;
        Time.timeScale = 1f;
        ApplyCursorState(paused: false);
    }

    private bool IsPausePanelOpen()
    {
        return pause_panel != null && pause_panel.gameObject.activeInHierarchy;
    }

    private void ApplyCursorState(bool paused)
    {
        if (is_mobile)
        {
            return;
        }

        if (paused)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (lockCursorDuringGameplay)
        {
            Cursor.lockState = gameplayLockMode;
            Cursor.visible = hideCursorDuringGameplay;
        }
    }

    private void ClearGameplayInput()
    {
        moveX = 0f;
        moveY = 0f;
        rotationX = 0f;
        rotationY = 0f;
        is_move = false;
        is_primary_fire = false;
        is_secondary_fire = false;
        if (motor != null)
        {
            motor.desiredMovementDirection = Vector3.zero;
        }
        if (GameSceneController.Instance != null && GameSceneController.Instance.player_controller != null)
        {
            GameSceneController.Instance.player_controller.CheckFireWeapon();
        }
    }

    // 0xb2034
    private void OnMoveButton(TUIControl control, int eventType, float wparam, float lparam, object data)
    {
        if (!is_mobile)
        {
            return;
        }
        if (eventType == 2 || eventType == 1)
        {
            moveX = wparam * Mathf.Cos(lparam);
            moveY = wparam * Mathf.Sin(lparam);
        }
        else if (eventType == 3)
        {
            moveX = 0f;
            moveY = 0f;
            move_joy.transform.localPosition = new Vector3(0f, 2000f, move_joy.transform.localPosition.z);
            move_event_rect.size = new Vector2(210f, 320f);
        }
    }

    // 0xb22d4
    private void OnFireEvent(TUIControl control, int eventType, float wparam, float lparam, object data)
    {
        if (!is_mobile)
        {
            return;
        }
        TUIInput tUIInput = (TUIInput)data;
        if (tUIInput.inputType == TUIInputType.Began)
        {
            is_primary_fire = false;
            is_secondary_fire = false;
            if (shoot_joy.GetComponent<TUIControlImpl>().PtInControl(tUIInput.position))
            {
                is_primary_fire = true;
                shoot_joy.GetComponent<TUIButtonJoystickSim>().SimPress(tUIInput);
                GameSceneController.Instance.player_controller.CheckFireWeapon();
                deputy_joy.GetComponent<TUIButtonClick>().m_bPressed = false;
                deputy_joy.GetComponent<TUIButtonClick>().Show();
            }
            else if (deputy_joy.GetComponent<TUIButtonClick>().PtInControl(tUIInput.position))
            {
                is_secondary_fire = true;
                GameSceneController.Instance.player_controller.CheckFireWeapon();
                deputy_joy.GetComponent<TUIButtonClick>().m_bPressed = true;
                deputy_joy.GetComponent<TUIButtonClick>().Show();
            }
            shootingTouchFingerId = tUIInput.fingerId;
            lastFireTouch = tUIInput.position;
        }
        else if (tUIInput.inputType == TUIInputType.Moved)
        {
            if (shootingTouchFingerId == tUIInput.fingerId)
            {
                Vector2 vector = tUIInput.position - lastFireTouch;
                if (Fire)
                {
                    rotationX = vector.x * SensitivityVal * sensitivity_fire;
                    rotationY = vector.y * SensitivityVal * sensitivity_fire;
                }
                else
                {
                    rotationX = vector.x * SensitivityVal;
                    rotationY = vector.y * SensitivityVal;
                }
                lastFireTouch = tUIInput.position;
            }
        }
        else if (tUIInput.inputType == TUIInputType.Ended && shootingTouchFingerId == tUIInput.fingerId)
        {
            is_primary_fire = false;
            is_secondary_fire = false;
            shootingTouchFingerId = -1;
            deputy_joy.GetComponent<TUIButtonClick>().m_bPressed = false;
            deputy_joy.GetComponent<TUIButtonClick>().Show();
        }
    }

    // 0xb2840
    private void OnMoveStart(TUIControl control, int eventType, float wparam, float lparam, object data)
    {
        if (!is_mobile)
        {
            return;
        }
        TUIInput tUIInput = (TUIInput)data;
        if (tUIInput.inputType == TUIInputType.Began)
        {
            if (!move_joy.GetComponent<TUIButtonJoystickSim>().m_bPressed)
            {
                move_joy.transform.localPosition = new Vector3(tUIInput.position.x, tUIInput.position.y, move_joy.transform.localPosition.z);
                move_joy.GetComponent<TUIButtonJoystickSim>().SimPress(tUIInput);
                move_event_rect.size = new Vector2(0f, 0f);
            }
        }
        else if (tUIInput.inputType == TUIInputType.Moved)
        {
        }
        else if (tUIInput.inputType == TUIInputType.Ended)
        {
        }
    }
}