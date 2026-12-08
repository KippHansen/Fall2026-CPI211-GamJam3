using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using TMPro;

public class Settingsmenu : MonoBehaviour
{
    public AudioMixer audioMixer;

    [Header("UI Controls")]
    public TMP_Dropdown cameraDropdown;
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    private const string CameraPrefKey = "SelectedCameraIndex";
    private const string MasterPrefKey = "MasterVolume";
    private const string MusicPrefKey = "MusicVolume";
    private const string SFXPrefKey = "SFXVolume";

    void Start()
    {
        SyncUIAndAudio();
    }

    void OnEnable()
    {
        SyncUIAndAudio();

        if (cameraDropdown != null)
            cameraDropdown.onValueChanged.AddListener(SaveCameraChoice);
        else
            Debug.LogWarning($"[Settingsmenu on {gameObject.name}] cameraDropdown is NOT assigned!");

        if (masterSlider != null)
            masterSlider.onValueChanged.AddListener(SetMasterVolume);
        else
            Debug.LogWarning($"[Settingsmenu on {gameObject.name}] masterSlider is NOT assigned!");

        if (musicSlider != null)
            musicSlider.onValueChanged.AddListener(SetMusicVolume);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.AddListener(SetSFXVolume);
    }

    void OnDisable()
    {
        if (cameraDropdown != null)
            cameraDropdown.onValueChanged.RemoveListener(SaveCameraChoice);

        if (masterSlider != null)
            masterSlider.onValueChanged.RemoveListener(SetMasterVolume);

        if (musicSlider != null)
            musicSlider.onValueChanged.RemoveListener(SetMusicVolume);

        if (sfxSlider != null)
            sfxSlider.onValueChanged.RemoveListener(SetSFXVolume);
    }

    public void SyncUIAndAudio()
    {
        ApplySavedAudio();

        int savedIndex = PlayerPrefs.GetInt(CameraPrefKey, 0);
        ApplyCameraChoice(savedIndex);

        if (cameraDropdown != null)
        {
            cameraDropdown.SetValueWithoutNotify(savedIndex);
            cameraDropdown.RefreshShownValue();
        }

        if (masterSlider != null)
            masterSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(MasterPrefKey, 0f));

        if (musicSlider != null)
            musicSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(MusicPrefKey, 0f));

        if (sfxSlider != null)
            sfxSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat(SFXPrefKey, 0f));
    }

    public void ApplySavedAudio()
    {
        if (audioMixer == null)
        {
            Debug.LogError($"[Settingsmenu on {gameObject.name}] AudioMixer is NULL!");
            return;
        }

        audioMixer.SetFloat("Volume", PlayerPrefs.GetFloat(MasterPrefKey, 0f));
        audioMixer.SetFloat("Music", PlayerPrefs.GetFloat(MusicPrefKey, 0f));
        audioMixer.SetFloat("SFX", PlayerPrefs.GetFloat(SFXPrefKey, 0f));
    }

    public void SetMasterVolume(float masterVolume)
    {
        Debug.Log($"[Settingsmenu] Master Slider moved to: {masterVolume}");
        if (audioMixer != null)
        {
            bool ok = audioMixer.SetFloat("Volume", masterVolume);
            if (!ok) Debug.LogError("[Settingsmenu] AudioMixer has NO exposed parameter named 'Volume'!");
        }
        PlayerPrefs.SetFloat(MasterPrefKey, masterVolume);
        PlayerPrefs.Save();
    }

    public void SetMusicVolume(float musicVolume)
    {
        Debug.Log($"[Settingsmenu] Music Slider moved to: {musicVolume}");
        if (audioMixer != null)
        {
            bool ok = audioMixer.SetFloat("Music", musicVolume);
            if (!ok) Debug.LogError("[Settingsmenu] AudioMixer has NO exposed parameter named 'Music'!");
        }
        PlayerPrefs.SetFloat(MusicPrefKey, musicVolume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float sfxVolume)
    {
        Debug.Log($"[Settingsmenu] SFX Slider moved to: {sfxVolume}");
        if (audioMixer != null)
        {
            bool ok = audioMixer.SetFloat("SFX", sfxVolume);
            if (!ok) Debug.LogError("[Settingsmenu] AudioMixer has NO exposed parameter named 'SFX'!");
        }
        PlayerPrefs.SetFloat(SFXPrefKey, sfxVolume);
        PlayerPrefs.Save();
    }

    public void SaveCameraChoice(int index)
    {
        Debug.Log($"[Settingsmenu] Camera Dropdown changed to index: {index}");
        PlayerPrefs.SetInt(CameraPrefKey, index);
        PlayerPrefs.Save();
        ApplyCameraChoice(index);
    }

    public void ApplyCameraChoice(int index)
    {
        player_controller player = FindFirstObjectByType<player_controller>(FindObjectsInactive.Include);
        if (player == null)
        {
            Debug.LogError("[Settingsmenu] Could NOT find any player_controller in the scene!");
            return;
        }

        bool isFirstPerson = (index == 0);
        Debug.Log($"[Settingsmenu] Applying camera to {player.gameObject.name} | FirstPerson = {isFirstPerson}");

        if (player.player_camera != null)
        {
            player.player_camera.gameObject.SetActive(isFirstPerson);
            player.player_camera.enabled = isFirstPerson;
        }
        else
        {
            Debug.LogError("[Settingsmenu] player.player_camera is NULL!");
        }

        if (player.third_person_camera != null)
        {
            player.third_person_camera.gameObject.SetActive(!isFirstPerson);
            player.third_person_camera.enabled = !isFirstPerson;
        }
        else
        {
            Debug.LogError("[Settingsmenu] player.third_person_camera is NULL!");
        }
    }
}
