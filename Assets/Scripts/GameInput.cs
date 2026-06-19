using UnityEngine;

public class GameInput : MonoBehaviour {
    public static GameInput Instance { get; private set; }

    private PlayerInputActions playerInputActions;

    private void Awake() {
        if (Instance != null && Instance != this) {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        playerInputActions = new PlayerInputActions();
        playerInputActions.CarController.Enable();
    }

    private void OnDestroy() {
        if (Instance == this) {
            Instance = null;
        }

        playerInputActions?.CarController.Disable();
        playerInputActions?.Dispose();
    }

    public float GetAccelerateInput() {
        return playerInputActions.CarController.Accelerate.ReadValue<float>();
    }

    public float GetDecelerateInput() {
        return playerInputActions.CarController.Decelerate.ReadValue<float>();
    }

    public float GetSteerInput() {
        float steer = 0f;
        steer -= playerInputActions.CarController.SteerLeft.ReadValue<float>();
        steer += playerInputActions.CarController.SteerRight.ReadValue<float>();
        return Mathf.Clamp(steer, -1f, 1f);
    }
}