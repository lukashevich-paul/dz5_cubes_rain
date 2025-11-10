using TMPro;
using UnityEngine;

public class TextInfo : MonoBehaviour
{
    [SerializeField] private SpawnerMember _spawner;

    [SerializeField] private TextMeshProUGUI _createdText;
    [SerializeField] private TextMeshProUGUI _spawnedText;
    [SerializeField] private TextMeshProUGUI _activeText;

    private void OnEnable()
    {
        UpdateText();
        _spawner.ChangedCountInPool += UpdateText;
    }

    private void OnDisable()
    {
        _spawner.ChangedCountInPool -= UpdateText;
    }

    private void UpdateText()
    {
        _createdText.text = "created: " + _spawner.GetCreatedCount();
        _spawnedText.text = "spawned: " + _spawner.GetSpawnedCount();
        _activeText.text = "active: " + _spawner.GetActiveCount();
    }
}
