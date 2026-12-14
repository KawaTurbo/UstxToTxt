using System;
using System.Collections.Generic;
using System.Text;

namespace UstxToTxt.Services
{
    internal class NotesConsistencyChecker
    {
        public enum IssueSeverity
        {
            Warning,
            Error
        }

        public enum IssueType
        {
            EmptyLyric
        }

        public class ConsistencyIssue(
            IssueSeverity severity,
            IssueType type,
            string message,
            double startSeconds)
        {
            public IssueSeverity Severity { get; } = severity;

            public IssueType Type { get; } = type;

            public string Message { get; } = message;

            public double StartSeconds { get; } = startSeconds;
        }

        public static List<ConsistencyIssue> CheckConsistency(List<TimedNote> timedNotes)
        {
            var issues = new List<ConsistencyIssue>();

            for (int i = 0; i < timedNotes.Count; i++)
            {
                var note = timedNotes[i];

                if (string.IsNullOrEmpty(note.Lyric))
                {
                    issues.Add(new ConsistencyIssue(
                        IssueSeverity.Warning,
                        IssueType.EmptyLyric,
                        $"{Math.Round(note.StartSeconds, 2, MidpointRounding.AwayFromZero)}秒付近のノートに歌詞がありません",
                        note.StartSeconds
                    ));
                }
            }

            return issues;
        }

    }
}
