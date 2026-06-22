using System.Collections.Generic;
using UnityEngine;

namespace Last90.UI
{
    public class UIManager : MonoBehaviour
    {
        public static UIManager Instance { get; private set; }

        [SerializeField] private Transform _panelContainer;
        [SerializeField] private Transform _popupContainer;

        private Dictionary<string, UIPanel> _panels = new();
        private Stack<UIPopup> _popupStack = new();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void RegisterPanel(string panelName, UIPanel panel)
        {
            _panels[panelName] = panel;
            panel.gameObject.SetActive(false);
        }

        public void ShowPanel(string panelName)
        {
            if (_panels.TryGetValue(panelName, out var panel))
            {
                panel.gameObject.SetActive(true);
                panel.Show();
            }
        }

        public void HidePanel(string panelName)
        {
            if (_panels.TryGetValue(panelName, out var panel))
            {
                panel.Hide();
                panel.gameObject.SetActive(false);
            }
        }

        public void ShowPopup(UIPopup popup)
        {
            popup.transform.SetParent(_popupContainer, false);
            popup.gameObject.SetActive(true);
            _popupStack.Push(popup);
        }

        public void CloseCurrentPopup()
        {
            if (_popupStack.Count > 0)
            {
                var popup = _popupStack.Pop();
                popup.Close();
                Destroy(popup.gameObject);
            }
        }

        public void CloseAllPopups()
        {
            while (_popupStack.Count > 0)
                CloseCurrentPopup();
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }

    public abstract class UIPanel : MonoBehaviour
    {
        public virtual void Show() { }
        public virtual void Hide() { }
    }

    public abstract class UIPopup : MonoBehaviour
    {
        public virtual void Close() { }
    }
}