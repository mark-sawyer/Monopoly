using UnityEngine;

[CreateAssetMenu(menuName = "Sounds/WillHannahSound")]
internal class WillHannahSound : ScriptableObject {
    [SerializeField] private AudioClip willSound;
    [SerializeField] private AudioClip hannahSound;
    private static bool isWillsTurn;


    private void OnEnable() {
        isWillsTurn = Random.Range(0, 2) == 0;
    }
    internal AudioClip playCorrectSound() {
        isWillsTurn = !isWillsTurn;
        if (isWillsTurn) return willSound;
        else return hannahSound;
    }
}
