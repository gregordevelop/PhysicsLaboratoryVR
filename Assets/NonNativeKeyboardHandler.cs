using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using Microsoft.MixedReality.Toolkit.Experimental.UI;

public class NonNativeKeyboardHandler : MonoBehaviour, IPointerClickHandler
{
    private TMP_InputField inputField;
    private static NonNativeKeyboardHandler activeHandler;

    private void Awake()
    {
        inputField = GetComponent<TMP_InputField>();
        Debug.Log($"🔧 Awake() wywołane na {gameObject.name}");
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log($"🟢 OnPointerClick() wywołane dla {gameObject.name}");

        if (NonNativeKeyboard.Instance == null)
        {
            Debug.LogError("❌ Brak instancji NonNativeKeyboard w scenie!");
            return;
        }

        // Odłącz poprzedniego handlera
        if (activeHandler != null && activeHandler != this)
        {
            NonNativeKeyboard.Instance.OnTextUpdated -= activeHandler.UpdateInputText;
            NonNativeKeyboard.Instance.OnClosed -= activeHandler.CloseKeyboard;
        }

        // Ustaw nowego aktywnego handlera
        activeHandler = this;

        var keyboard = NonNativeKeyboard.Instance;

        // 🔹 Połącz klawiaturę z tym polem
        keyboard.InputField = inputField;

        // 🔹 Ustaw startowy tekst w klawiaturze
        keyboard.InputField.text = inputField.text;
        keyboard.InputField.caretPosition = keyboard.InputField.text.Length;

        // 🔹 Pokaż klawiaturę numeryczną
        keyboard.PresentNumericKeyboard();

        // 🔹 Ustaw pozycję przed kamerą
        PositionKeyboardRelativeToCamera();

        // 🔹 Podłącz eventy
        keyboard.OnTextUpdated += UpdateInputText;
        keyboard.OnClosed += CloseKeyboard;
    }

    private void UpdateInputText(string newText)
    {
        if (activeHandler == this && inputField != null)
        {
            inputField.text = newText;
        }
    }

    private void CloseKeyboard(object sender, EventArgs e)
    {
        Debug.Log($"🔒 Klawiatura zamknięta dla pola: {gameObject.name}");

        NonNativeKeyboard.Instance.OnTextUpdated -= UpdateInputText;
        NonNativeKeyboard.Instance.OnClosed -= CloseKeyboard;

        if (activeHandler == this)
            activeHandler = null;

        // 🔹 Przywróć focus na pole, jeśli chcesz
        inputField.ActivateInputField();
    }

    private void PositionKeyboardRelativeToCamera()
    {
        Camera cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("⚠️ Brak kamery głównej! Nie można ustawić pozycji klawiatury.");
            return;
        }

        Vector3 forward = cam.transform.forward;
        Vector3 cameraPos = cam.transform.position;
        float distance = 0.6f;       // odległość przed kamerą
        float verticalOffset = -0.3f; // lekko poniżej środka widoku

        Vector3 offset = forward * distance + Vector3.up * verticalOffset;
        NonNativeKeyboard.Instance.transform.position = cameraPos + offset;
        NonNativeKeyboard.Instance.transform.rotation = Quaternion.LookRotation(forward, Vector3.up);
    }
}
