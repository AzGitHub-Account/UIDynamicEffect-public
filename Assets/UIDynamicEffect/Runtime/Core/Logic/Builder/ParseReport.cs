using System.Text;
using System.Collections.Generic;

namespace UIDynamicEffect.Runtime
{
    public sealed class ParseReport
    {
        private readonly List<ParseIssue> _issues = new List<ParseIssue>();
        public IReadOnlyList<ParseIssue> Issues => _issues;
        public bool HasError { get; private set; }

        public void Error(ParseIssueKind kind, string dataPath, string nodeType, string message)
        {
            HasError = true;
            _issues.Add(new ParseIssue(kind, dataPath, nodeType, message));
            Log.Err($"[ParseReport] {_issues[_issues.Count - 1]}");
        }

        public void Warning(ParseIssueKind kind, string dataPath, string nodeType, string message)
        {
            _issues.Add(new ParseIssue(kind, dataPath, nodeType, message));
            Log.Warn($"[ParseReport] {_issues[_issues.Count - 1]}");
        }

        public string ToSummary()
        {
            if (_issues.Count == 0) { return "ok"; }

            var sb = new StringBuilder(128);
            sb.Append(HasError ? "FAILED" : "WARN")
                .Append(' ')
                .Append(_issues.Count)
                .Append(" issue(s): ");

            for (int i = 0; i < _issues.Count && i < 8; i++)
                sb.Append(_issues[i].Kind)
                    .Append('@')
                    .Append(_issues[i].DataPath)
                    .Append("; ");
            return sb.ToString();
        }

        public void Reset()
        {
            _issues.Clear();
            HasError = false;
        }
    }
}