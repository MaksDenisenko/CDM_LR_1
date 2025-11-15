using System;

[Serializable]
public class AxisData
{
    public float min_position;
    public float max_position;
    public float current_position;
    public string units;
}

[Serializable]
public class AxesData
{
    public AxisData x;
    public AxisData y;
    public AxisData z;
    public AxisData a;
    public AxisData c;
}

[Serializable]
public class SpindleData
{
    public float position;
    public int speed;
    public string units;
}

[Serializable]
public class ToolChangerData
{
    public int current_tool;
    public string position;
}

[Serializable]
public class WorkpieceZeroData
{
    public float x;
    public float y;
    public float z;
}

[Serializable]
public class CNCMachineData
{
    public string machine_id;
    public string model;
    public AxesData axes;
    public SpindleData spindle;
    public ToolChangerData tool_changer;
    public WorkpieceZeroData workpiece_zero;
    public string timestamp;
    public string status;
}

[Serializable]
public class RootData
{
    public CNCMachineData cnc_machine;
}