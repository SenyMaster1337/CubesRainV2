using TMPro;
using UnityEngine;

public class InfoText : MonoBehaviour
{
    [SerializeField] private TMP_Text _value;

    public void ChangeText(int value)
    {
        _value.SetText($"{value}");
    }
}