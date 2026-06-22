using System.Collections.Generic;
using UnityEngine;
using Last90.Data;

namespace Last90.Systems.Timeline
{
    public class TimelineManager : MonoBehaviour
    {
        public static TimelineManager Instance { get; private set; }

        public TimelineBranch CurrentBranch { get; private set; } = TimelineBranch.None;
        public bool BranchSelected { get; private set; } = false;

        private int _outingCount = 0;
        private float _totalRadiation = 0f;
        private float _totalSanity = 100f;

        public event System.Action<TimelineBranch> OnBranchSelected;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        public void RecordOuting()
        {
            _outingCount++;
        }

        public void RecordRadiation(float amount)
        {
            _totalRadiation += amount;
        }

        public void RecordSanity(float amount)
        {
            _totalSanity = amount;
        }

        public void CheckBranchPoint(int currentDay)
        {
            if (BranchSelected || currentDay < 15) return;

            if (_totalRadiation > 200)
            {
                SelectBranch(TimelineBranch.Mutation);
            }
            else if (_totalSanity < 100)
            {
                SelectBranch(TimelineBranch.Madness);
            }
            else if (_outingCount >= 5)
            {
                SelectBranch(TimelineBranch.Exploration);
            }
            else
            {
                SelectBranch(TimelineBranch.Holdout);
            }
        }

        private void SelectBranch(TimelineBranch branch)
        {
            CurrentBranch = branch;
            BranchSelected = true;
            OnBranchSelected?.Invoke(branch);
            Core.EventBus.Publish(Core.GameEvents.BRANCH_SELECTED, branch);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }
    }
}