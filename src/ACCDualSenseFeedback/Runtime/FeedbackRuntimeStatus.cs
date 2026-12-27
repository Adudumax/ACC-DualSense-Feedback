using ACCDualSenseFeedback.Telemetry;
using ACCDualSenseFeedback.Gyro;

namespace ACCDualSenseFeedback.Runtime;

internal readonly record struct FeedbackRuntimeStatus(
    TelemetrySnapshot Telemetry,
    bool AccConnected,
    bool DualSenseConnected,
    bool TelemetryStale,
    bool InputBridgeConnected,
    long FramesRead,
    long FramesWritten,
    byte NativeLargeMotor,
    byte NativeSmallMotor,
    int LeftTriggerMode,
    int RightTriggerMode,
    GyroRuntimeStatus? Gyro = null,
    // 是否处于 OpenDS 直通模式（只写手柄输出，不桥接输入）。
    bool OpenDsPassthrough = false);
