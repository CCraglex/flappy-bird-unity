using TMPro;
using UnityEngine;

public class ScoreRenderer : MonoBehaviour
{
    [SerializeField] private PipeSpawner scoreHolder;
    [SerializeField] private TextMeshProUGUI rndrr;

    private void Update()
        => rndrr.text = scoreHolder.Score.ToString();
}