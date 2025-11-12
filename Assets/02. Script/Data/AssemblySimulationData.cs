using UnityEngine;

[System.Serializable]
public class AssemblySimulationData
{
    public float frame_bkt_lh_h;     // LH측 브라켓 높이
    public float frame_bkt_rh_h;     // RH측 브라켓 높이
    public float frame_bkt_lh_hw;    // LH측 브라켓 반분폭
    public float frame_bkt_rh_hw;    // RH측 브라켓 반분폭
    public float ovhg_final_lh_dist; // 최종 Lamp–Mast LH 간격 (LH 쪽 기울기 입력)
    public float ovhg_final_rh_dist; // 최종 Lamp–Mast RH 간격 (RH 쪽 기울기 입력)
}
