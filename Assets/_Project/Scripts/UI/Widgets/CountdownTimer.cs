using UnityEngine;
using TMPro;

namespace Last90.UI.Widgets
{
    public class CountdownTimer : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _timerText;
        [SerializeField] private Animator _animator;

        private float _timeRemaining;
        private bool _isRunning;

        public void SetTime(float time)
        {
            _timeRemaining = time;
            UpdateDisplay();
        }

        public void StartTimer()
        {
            _isRunning = true;
        }

        public void StopTimer()
        {
            _isRunning = false;
        }

        private void Update()
        {
            if (!_isRunning) return;

            _timeRemaining -= Time.deltaTime;
            if (_timeRemaining < 0) _timeRemaining = 0;
            UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            int minutes = Mathf.FloorToInt(_timeRemaining / 60);
            int seconds = Mathf.FloorToInt(_timeRemaining % 60);
            if (_timerText != null)
                _timerText.text = $"{minutes:00}:{seconds:00}";
        }

        public void SetPhase(int phase)
        {
            if (_animator != null)
                _animator.SetInteger("Phase", phase);
        }
    }
}