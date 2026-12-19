using UnityEngine;

public class Hud : MonoBehaviour
{
    [Header("Scene")]
    [SerializeField] private Player _player;
    [SerializeField] private Game _game;
    [SerializeField] private ScoreCounter _scoreCounter;

    [Header("Views")]
    [SerializeField] private CanvasGroup _gameplayGroup;
    [SerializeField] private HealthView _healthView;
    [SerializeField] private AmmoView _ammoView;
    [SerializeField] private ScoreView _scoreView;
    [SerializeField] private HitIndicator _hitIndicator;
    [SerializeField] private EmotionBar _emotionBar;
    [SerializeField] private DefeatView _defeatView;

    private void Start()
    {
        _healthView.Init(_player);
        _ammoView.Init(_player.Weapon);
        _scoreView.Init(_scoreCounter);
        _hitIndicator.Init(_player);
        _emotionBar.Init(_player);
        _defeatView.Init(_game, _scoreCounter);

        _game.Ended += HideGameplay;
    }

    private void OnDestroy()
    {
        if (_game != null)
        {
            _game.Ended -= HideGameplay;
        }
    }

    private void HideGameplay()
    {
        _gameplayGroup.alpha = 0f;
    }
}
