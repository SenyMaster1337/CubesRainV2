using TMPro;
using UnityEngine;

public class InfoText : MonoBehaviour
{
    [SerializeField] private TMP_Text _value;

    public IObserverSubscriber<int> _observerSubscriber;

    private void OnDisable() => _observerSubscriber.Unsubscribe(ChangeText);

    public void Init(IObserverSubscriber<int> observerSubscriber)
    {
        _observerSubscriber = observerSubscriber;
        _observerSubscriber.Subscribe(ChangeText);
    }

    public void ChangeText(int value)
    {
        _value.SetText($"{value}");
    }
}