using UnityEngine;

[CreateAssetMenu(menuName = "Sounds/RandomAudioClip")]
internal class RandomAudioClip : ScriptableObject {
    [SerializeField] private AudioClip[] audioClips;

    internal AudioClip getRandom() {
        int index = Random.Range(0, audioClips.Length);
        return audioClips[index];
    }
}
