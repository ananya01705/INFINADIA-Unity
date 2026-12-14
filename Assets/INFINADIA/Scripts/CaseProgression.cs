using System;
using System.Collections.Generic;
using System.Linq;

namespace Infinadia
{
    public sealed class CaseProgression
    {
        private readonly MysteryCase _case;
        private readonly HashSet<string> _discovered = new HashSet<string>();
        public IReadOnlyCollection<string> Discovered => _discovered;
        public event Action<Evidence> EvidenceDiscovered;

        public CaseProgression(MysteryCase mysteryCase) { _case = mysteryCase ?? throw new ArgumentNullException(nameof(mysteryCase)); }

        public bool IsAvailable(Evidence evidence)
        {
            if (evidence == null || _discovered.Contains(evidence.id)) return false;
            return evidence.requires == null || evidence.requires.All(_discovered.Contains);
        }

        public IReadOnlyList<Evidence> GetAvailableEvidence()
        {
            return (_case.evidence ?? Array.Empty<Evidence>()).Where(IsAvailable).ToList();
        }

        public bool Discover(string evidenceId)
        {
            var evidence = (_case.evidence ?? Array.Empty<Evidence>()).FirstOrDefault(x => x.id == evidenceId);
            if (!IsAvailable(evidence)) return false;
            _discovered.Add(evidence.id);
            EvidenceDiscovered?.Invoke(evidence);
            return true;
        }

        public IReadOnlyList<Theory> GetAvailableTheories()
        {
            return (_case.theories ?? Array.Empty<Theory>())
                .Where(t => t.requires != null && t.requires.All(_discovered.Contains)).ToList();
        }

        public bool IsCaseComplete => GetAvailableTheories().Count > 0 &&
            GetAvailableTheories().All(t => t.requires.All(_discovered.Contains));
    }
}
