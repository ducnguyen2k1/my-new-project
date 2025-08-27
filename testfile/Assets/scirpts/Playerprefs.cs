using UnityEngine;

public class ColorSaverPrefs : MonoBehaviour
{
    public Renderer targetRenderer; // Gán vào Cube hoặc Sphere trong Editor

    void Start()
    {
        LoadColor(); // Tải màu lúc khởi động
    }

    public void SaveColor(Color color)
    {
        PlayerPrefs.SetFloat("ColorR", color.r);
        PlayerPrefs.SetFloat("ColorG", color.g);
        PlayerPrefs.SetFloat("ColorB", color.b);
        PlayerPrefs.Save();

        Debug.Log("Màu đã được lưu bằng PlayerPrefs");
    }

    public void LoadColor()
    {
        float r = PlayerPrefs.GetFloat("ColorR", 1f);
        float g = PlayerPrefs.GetFloat("ColorG", 1f);
        float b = PlayerPrefs.GetFloat("ColorB", 1f);

        Color loadedColor = new Color(r, g, b);
        targetRenderer.material.color = loadedColor;

        Debug.Log("PlayerPrefs Done");
    }
}
