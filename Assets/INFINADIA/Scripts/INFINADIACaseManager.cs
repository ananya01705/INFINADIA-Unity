using System;
using System.Linq;
using UnityEngine;

namespace Infinadia
{
    public sealed class INFINADIACaseManager : MonoBehaviour
    {
        [SerializeField] private TextAsset caseLibraryJson;
        [SerializeField] private int startingCaseIndex;
        public CaseLibrary Library { get; private set; }
        public MysteryCase ActiveCase { get; private set; }
        public CaseProgression Progression { get; private set; }

        private void Awake()
        {
            if (caseLibraryJson == null) { Debug.LogError("Assign Assets/INFINADIA/SharedData/cases.json in the Inspector."); return; }
            try
            {
                Library = JsonUtility.FromJson<CaseLibrary>(caseLibraryJson.text);
                if (Library?.cases == null || Library.cases.Length == 0) throw new InvalidOperationException("Case library is empty.");
                LoadCase(Mathf.Clamp(startingCaseIndex, 0, Library.cases.Length - 1));
            }
            catch (Exception exception) { Debug.LogError($"INFINADIA case data failed to load: {exception.Message}"); }
        }

        public void LoadCase(string caseId)
        {
            var index = Array.FindIndex(Library.cases, item => item.id == caseId);
            if (index < 0) { Debug.LogWarning($"Unknown case id: {caseId}"); return; }
            LoadCase(index);
        }

        public void LoadCase(int index)
        {
            if (Library?.cases == null || index < 0 || index >= Library.cases.Length) return;
            ActiveCase = Library.cases[index];
            Progression = new CaseProgression(ActiveCase);
            Progression.EvidenceDiscovered += evidence => Debug.Log($"Evidence found: {evidence.title}");
            Debug.Log($"Loaded {ActiveCase.title}. Available evidence: {string.Join(", ", Progression.GetAvailableEvidence().Select(x => x.title))}");
        }

        public bool DiscoverEvidence(string evidenceId) => Progression != null && Progression.Discover(evidenceId);
    }
}
