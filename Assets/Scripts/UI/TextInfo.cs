using TMPro;
using UnityEngine;

public class TextInfo : MonoBehaviour
{
    public SpawnerMember _spawner;

    [SerializeField] private TextMeshProUGUI _createdText;
    [SerializeField] private TextMeshProUGUI _spawnedText;
    [SerializeField] private TextMeshProUGUI _activeText;

    private void Update()
    {
        _createdText.text = "created: " + _spawner.GetCreatedCount();
        _spawnedText.text = "spawned: " + _spawner.GetSpawnedCount();
        _activeText.text = "active: " + _spawner.GetActiveCount();
    }
}
