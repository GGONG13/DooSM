using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CameraCaptureController : MonoBehaviour
{
    public Camera targetCamera;

    public GameObject popupGroup;            // 이미지 + 텍스트 묶음
    public RawImage previewImage;           // 이미지 미리보기
    public TextMeshProUGUI popupText;       // "저장되었습니다" 텍스트

    public int captureWidth = 1920;
    public int captureHeight = 1080;

    private Texture2D _screenshot;

    private void Start()
    {
        if (popupGroup != null)
        {
            popupGroup.SetActive(false); // 시작 시 숨김
        }
    }

    public void CaptureScreenshot()
    {
        StartCoroutine(CaptureAndShowPopup());
    }

    private IEnumerator CaptureAndShowPopup()
    {
        RenderTexture rt = new RenderTexture(captureWidth, captureHeight, 24);
        targetCamera.targetTexture = rt;

        _screenshot = new Texture2D(captureWidth, captureHeight, TextureFormat.RGB24, false);
        targetCamera.Render();

        RenderTexture.active = rt;
        _screenshot.ReadPixels(new Rect(0, 0, captureWidth, captureHeight), 0, 0);
        _screenshot.Apply();

        targetCamera.targetTexture = null;
        RenderTexture.active = null;
        Destroy(rt);

        byte[] bytes = _screenshot.EncodeToPNG();
        string path = Path.Combine(Application.persistentDataPath, "screenshot.png");
        File.WriteAllBytes(path, bytes);

        Debug.Log($"📸 저장 완료: {path}");

        // UI에 표시
        if (popupGroup != null)
        {
            if (previewImage != null) previewImage.texture = _screenshot;
            if (popupText != null) popupText.text = "해당 화면이 저장되었습니다.";
            popupGroup.SetActive(true);

            yield return new WaitForSeconds(3f);
            popupGroup.SetActive(false);
        }
    }
}