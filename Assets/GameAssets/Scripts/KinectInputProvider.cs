using UnityEngine;
using com.rfilkov.kinect;

public class KinectInputProvider : MonoBehaviour
{
    [Header("Kết nối")]
    public RunPlayerController playerController;

    [Header("Cấu hình Ngưỡng (Thresholds)")]
    // Đã chỉnh lại số liệu dựa trên Log thực tế của Giang
    public float jumpThreshold = 0.15f;  // Log cao nhất là 0.22 -> Đặt 0.15 là an toàn
    public float slideThreshold = -0.15f; // Log thấp nhất là -0.26 -> Đặt -0.15 cho dễ cúi
    public float laneThreshold = 0.35f;

    [Header("Cấu hình Gameplay")]
    public float actionCooldown = 0.8f; // Thời gian nghỉ giữa 2 lần nhảy/cúi (giây)

    // Private variables
    private KinectManager kinectManager;
    private Vector3 initialPos;
    private bool isCalibrated = false;
    private float nextActionTime = 0f; // Biến đếm thời gian hồi chiêu

    void Start()
    {
        kinectManager = KinectManager.Instance;
    }

    void Update()
    {
        if (!kinectManager || !kinectManager.IsInitialized()) return;

        ulong userId = kinectManager.GetPrimaryUserID();
        if (userId == 0) return;

        Vector3 currentPos = kinectManager.GetUserPosition(userId);

        // --- 1. LẤY MỐC CHUẨN (Calibration) ---
        // Bấm Space để reset thủ công nếu thấy bị lệch
        if (Input.GetKeyDown(KeyCode.Space) || !isCalibrated)
        {
            initialPos = currentPos;
            isCalibrated = true;
            Debug.Log("<color=green>--- RESET MỐC CHUẨN ---</color>");
        }

        // --- 2. TÍNH TOÁN DELTA ---
        float deltaY = currentPos.y - initialPos.y;
        float deltaX = currentPos.x - initialPos.x;

        // --- 3. TỰ ĐỘNG CÂN BẰNG (AUTO-ZERO) ---
        // Mẹo quan trọng: Nếu bạn đứng yên (deltaY nhỏ) trong thời gian dài
        // Code sẽ từ từ kéo mốc chuẩn về vị trí hiện tại của bạn.
        // Giúp sửa lỗi "Y luôn âm" do mỏi chân chùng gối.
        if (Mathf.Abs(deltaY) < 0.2f)
        {
            // Kéo mốc chuẩn về vị trí hiện tại một cách rất chậm
            initialPos.y = Mathf.Lerp(initialPos.y, currentPos.y, Time.deltaTime * 0.8f);
        }

        // In log để theo dõi
        // Debug.Log($"Delta Y: {deltaY:F2}"); 

        // --- 4. XỬ LÝ NHẢY / CÚI (Dùng Cooldown) ---
        // Chỉ nhận lệnh nếu đã hết thời gian chờ (Time.time > nextActionTime)
        if (Time.time > nextActionTime)
        {
            if (deltaY > jumpThreshold)
            {
                Debug.Log($"<color=yellow>JUMP! ({deltaY:F2})</color>");
                playerController.Jump();
                nextActionTime = Time.time + actionCooldown; // Đặt thời gian chờ lần tới
            }
            else if (deltaY < slideThreshold)
            {
                Debug.Log($"<color=cyan>SLIDE! ({deltaY:F2})</color>");
                playerController.Slide();
                nextActionTime = Time.time + actionCooldown; // Đặt thời gian chờ lần tới
            }
        }

        // --- 5. XỬ LÝ TRÁI / PHẢI ---
        if (deltaX < -laneThreshold) playerController.SetLane(0);
        else if (deltaX > laneThreshold) playerController.SetLane(2);
        else playerController.SetLane(1);
    }
}