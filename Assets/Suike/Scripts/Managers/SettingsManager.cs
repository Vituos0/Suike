using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour
{

    [Header("Elements")]
    [SerializeField] private GameObject resetPrompt;
    [SerializeField] private AudioSource BGMVolume;
    [SerializeField] private Slider volumeSlider;

    [Header("Data")]
    private const string VolumeData = "BGMVolume";
    // Start is called before the first frame update
    void Start()
    {
        UserVolumeProfile();
    }

    // Update is deleded
    public void ResetButtonCallback()
    {
        resetPrompt.SetActive(true);
    }
    public void ResetProgressYes()
    {
        PlayerPrefs.DeleteAll();
        SceneManager.LoadScene(0);
    }
    public void ResetProgressNo()
    {
        resetPrompt.SetActive(false);
    }
    public void ChangeVolume(float value)
    {
        if (BGMVolume != null)
        {
            // Áp dụng âm lượng ngay lập tức
            BGMVolume.volume = value;

            // LƯU vào máy: PlayerPrefs.SetFloat(tên_key, giá_trị)
            PlayerPrefs.SetFloat(VolumeData, value);
            // PlayerPrefs.Save(); // Không bắt buộc vì Unity tự save khi thoát, nhưng thêm vào cho chắc
        }
    }
    private void UserVolumeProfile()
    {
        // Lấy giá trị đã lưu. Nếu chưa bao giờ lưu (lần đầu mở game), mặc định sẽ là 0.7f
        float savedVolume = PlayerPrefs.GetFloat(VolumeData, 0.7f);

        // Cập nhật vị trí thanh Slider cho đúng với giá trị đã lưu
        if (volumeSlider != null)
        {
            volumeSlider.value = savedVolume;
        }

        // Áp dụng âm lượng cho AudioSource
        if (BGMVolume != null)
        {
            BGMVolume.volume = savedVolume;
        }
    }
}
