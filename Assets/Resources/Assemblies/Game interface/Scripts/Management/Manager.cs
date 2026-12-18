using System.Collections.Generic;
using UnityEngine;

public class Manager : MonoBehaviour {
    [SerializeField] private GameObject playerUI;
    [SerializeField] private GameObject gameUI;
    [SerializeField] private GameObject manageProperties;
    [SerializeField] private GameObject tokens;
    [SerializeField] private GameObject stateManager;



    #region Singleton boilerplate
    public static Manager Instance { get; private set; }
    private void OnEnable() {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    private void OnDestroy() {
        if (Instance == this) Instance = null;
    }
    #endregion



    #region MonoBehaviour
    private void Awake() {
        Resolution[] resolutions = Screen.resolutions;
        Resolution target = resolutions[resolutions.Length - 1];
        
        float targetAspect = 16f / 9f;
        float actualAspect = (float)target.width / target.height;
        int refresh = 60;
        if (Mathf.Abs(actualAspect - targetAspect) > 0.01f) {
            int width = Mathf.RoundToInt(target.height * targetAspect);
            Screen.SetResolution(width, target.height, FullScreenMode.ExclusiveFullScreen, refresh);
        }
        else {
            Screen.SetResolution(target.width, target.height, FullScreenMode.ExclusiveFullScreen, refresh);
        }
    }
    private void Start() {
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = -1;
    }
    private void Update() {
        if (Input.GetKeyDown(KeyCode.Escape)) {
            UIEventHub.Instance.call_EscapeClicked();
        }
        else if (Input.GetKeyDown(KeyCode.BackQuote)) {
            if (!playerUI.activeSelf) return;
            gameUI.GetComponent<GameUIPanelScaler>().resizePanel();
            playerUI.GetComponent<PlayerPanelManager>().scalePanels();
        }
    }
    #endregion



    #region public
    public void startGame(List<Token> tokens, List<PlayerColour> colours) {
        GameFactory gameFactory = new GameFactory();
        gameFactory.makeGame(tokens, colours);
        GameState.game = gameFactory.GameStateInfo;
        GameDataUpdater gameDataUpdater = new GameDataUpdater(gameFactory.GamePlayer);
        turnOnGameObjects();
    }
    #endregion



    #region private
    private void turnOnGameObjects() {
        playerUI.SetActive(true);
        gameUI.SetActive(true);
        manageProperties.SetActive(true);
        tokens.SetActive(true);
        stateManager.SetActive(true);
    }
    #endregion
}
