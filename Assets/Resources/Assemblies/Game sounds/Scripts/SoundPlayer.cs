using System.Collections;
using UnityEngine;

public class SoundPlayer : MonoBehaviour {
    [SerializeField] private AudioSource musicAudioSource;
    [SerializeField] private AudioSource soundEffectAudioSource;
    #region RandomAudioClips
    [SerializeField] private RandomAudioClip diceSounds;
    [SerializeField] private RandomAudioClip paperSounds;
    #endregion
    #region WillHannahSounds
    [SerializeField] private WillHannahSound cardDrawn;
    [SerializeField] private WillHannahSound correct;
    [SerializeField] private WillHannahSound dub;
    [SerializeField] private WillHannahSound dunDuuuuuuun;
    [SerializeField] private WillHannahSound flourish;
    [SerializeField] private WillHannahSound incorrect;
    [SerializeField] private WillHannahSound otherChime;
    [SerializeField] private WillHannahSound mupMooo;
    [SerializeField] private WillHannahSound questionChime;
    [SerializeField] private WillHannahSound tradeChime;
    [SerializeField] private WillHannahSound uhOh;
    #endregion
    #region AudioClips
    [SerializeField] private AudioClip applause;
    [SerializeField] private AudioClip brickLaying;
    [SerializeField] private AudioClip buttonDown;
    [SerializeField] private AudioClip buttonUp;
    [SerializeField] private AudioClip cardDrop;
    [SerializeField] private AudioClip congratulations;
    [SerializeField] private AudioClip ding;
    [SerializeField] private AudioClip dingDing;
    [SerializeField] private AudioClip dramaticWail;
    [SerializeField] private AudioClip moneyChing;
    [SerializeField] private AudioClip pop;
    [SerializeField] private AudioClip punch;
    [SerializeField] private AudioClip put;
    [SerializeField] private AudioClip[] risingBoms;
    [SerializeField] private AudioClip take;
    [SerializeField] private AudioClip tinyPut;
    [SerializeField] private AudioClip swoop;
    [SerializeField] private AudioClip unlockAndSqueak;
    [SerializeField] private AudioClip whistle;
    [SerializeField] private AudioClip winner;
    [SerializeField] private AudioClip wipe;
    #endregion



    #region Singleton boilerplate
    public static SoundPlayer Instance { get; private set; }
    private void OnEnable() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    private void OnDestroy() {
        if (Instance == this) Instance = null;
    }
    #endregion



    #region private
    private void playSound(AudioClip sound) {
        soundEffectAudioSource.PlayOneShot(sound);
    }
    private IEnumerator playSoundAndWait(AudioClip sound) {
        soundEffectAudioSource.clip = sound;
        soundEffectAudioSource.Play();
        while (soundEffectAudioSource.isPlaying) {
            yield return null;
        }
    }
    #endregion



    #region Sound effects
    public void play_Bom(int i) {
        playSound(risingBoms[i - 1]);
    }
    public void play_BrickLaying() => playSound(brickLaying);
    public void play_ButtonDown() => playSound(buttonDown);
    public void play_ButtonUp() => playSound(buttonUp);
    public void play_CardDrawn() => playSound(cardDrawn.playCorrectSound());
    public void play_CardDrop() => playSound(cardDrop);
    public void play_Congratulations(PlayerInfo playerInfo) {
        IEnumerator congratulationsSequence(AudioClip tokenSound, AudioClip colourSound) {
            yield return playSoundAndWait(applause);
            yield return playSoundAndWait(congratulations);
            yield return playSoundAndWait(colourSound);
            yield return playSoundAndWait(tokenSound);
            yield return playSoundAndWait(winner);
        }

        Token token = playerInfo.Token;
        PlayerColour colour = playerInfo.Colour;
        AudioClip tokenSound = TokenSoundDictionary.Instance.getTokenSound(token);
        AudioClip colourSound = TokenSoundDictionary.Instance.getColourSound(colour);
        StartCoroutine(congratulationsSequence(tokenSound, colourSound));
    }
    public void play_CorrectSound() => playSound(correct.playCorrectSound());
    public void play_DiceSound() => playSound(diceSounds.getRandom());
    public void play_DoublesDing(int doublesCount) {
        if (doublesCount == 1) playSound(ding);
        else if (doublesCount == 2) playSound(dingDing);
        else throw new System.Exception("Doubles count should only be one or two for ding sounds.");
    }
    public void play_DramaticWail() => playSound(dramaticWail);
    public void play_Dub() => playSound(dub.playCorrectSound());
    public void play_DunDuuuuuuun() => playSound(dunDuuuuuuun.playCorrectSound());
    public void play_Flourish() => playSound(flourish.playCorrectSound());
    public void play_IncorrectSound() => playSound(incorrect.playCorrectSound());
    public void play_MoneyChing() => playSound(moneyChing);
    public void play_MupMooo() => playSound(mupMooo.playCorrectSound());
    public void play_OtherChime() => playSound(otherChime.playCorrectSound());
    public void play_PaperSound() => playSound(paperSounds.getRandom());
    public void play_Pop() => playSound(pop);
    public void play_Punch() => playSound(punch);
    public void play_Put() => playSound(put);
    public void play_QuestionChime() => playSound(questionChime.playCorrectSound());
    public void play_Swoop() => playSound(swoop);
    public void play_Take() => playSound(take);
    public void play_TinyPut() => playSound(tinyPut);
    public void play_TradeChime() => playSound(tradeChime.playCorrectSound());
    public void play_UhOh() => playSound(uhOh.playCorrectSound());
    public void play_UnlockAndSqueak() => playSound(unlockAndSqueak);
    public void play_Whistle() => playSound(whistle);
    public void play_Wipe() => playSound(wipe);
    #endregion



    #region Music
    public void toggleMusic() {
        musicAudioSource.enabled = !musicAudioSource.enabled;
    }
    #endregion
}
