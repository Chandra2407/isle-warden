using UnityEngine;
using UnityEngine.UI;

public class TimeOfDayDropdownUI : MonoBehaviour
{
    [SerializeField] private TimeOfDayController controller;
    [SerializeField] private Button toggleButton;
    [SerializeField] private RectTransform optionsRoot;
    [SerializeField] private Text captionText;
    [SerializeField] private Button[] optionButtons;
    [SerializeField] private Text[] optionLabels;

    private void Start()
    {
        if (controller == null)
            return;

        if (optionsRoot != null)
            optionsRoot.gameObject.SetActive(false);

        if (toggleButton != null)
            toggleButton.onClick.AddListener(ToggleOptions);

        int count = Mathf.Min(
            controller.PresetCount,
            optionButtons != null ? optionButtons.Length : 0);

        for (int i = 0; i < count; i++)
        {
            int index = i;

            if (optionLabels[i] != null)
                optionLabels[i].text = controller.GetPresetName(i);

            if (optionButtons[i] != null)
                optionButtons[i].onClick.AddListener(delegate { SelectPreset(index); });
        }

        controller.OnTimeOfDayChanged += HandleTimeOfDayChanged;
        HandleTimeOfDayChanged(controller.CurrentIndex);
    }

    private void OnDestroy()
    {
        if (controller != null)
            controller.OnTimeOfDayChanged -= HandleTimeOfDayChanged;

        if (toggleButton != null)
            toggleButton.onClick.RemoveListener(ToggleOptions);
    }

    private void ToggleOptions()
    {
        if (optionsRoot == null)
            return;

        optionsRoot.gameObject.SetActive(!optionsRoot.gameObject.activeSelf);
    }

    private void SelectPreset(int index)
    {
        if (controller != null)
            controller.ApplyPreset(index);

        if (optionsRoot != null)
            optionsRoot.gameObject.SetActive(false);
    }

    private void HandleTimeOfDayChanged(int index)
    {
        if (captionText != null && controller != null)
            captionText.text = controller.GetPresetName(index);
    }
}
