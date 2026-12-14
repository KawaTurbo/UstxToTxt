using System;
using System.Collections.Generic;
using System.Text;
using static UstxToTxt.Services.NotesExtractor;
using static UstxToTxt.Models.UstxData;
using UstxToTxt.Models;

namespace UstxToTxt.Services
{
    public class TimedNote
    {
        public double RestBefore { get; set; }
        public double StartSeconds { get; set; }
        public double EndSeconds { get; set; }
        public string Lyric { get; set; } = string.Empty;
    }

    class TempoConverter(List<UstxData.Tempo> tempos)
    {
        private const int TICKS_PER_QUARTER_NOTE = 480;

        private readonly List<Tempo> _tempos = tempos
                .OrderBy(tempo => tempo.Position)
                .ToList();

        // ノートを時間情報に変換し、直前のノートとの時間差を休符として保持する
        public List<TimedNote> ConvertToTimedNotes(List<NoteEvent> notes)
        {
            var timedNotes = new List<TimedNote>();

            double previousEndSeconds = 0.0;

            foreach (var note in notes)
            {
                double startSeconds = TickToSeconds(note.StartTick);

                double endSeconds = TickToSeconds(note.StartTick + note.Duration);

                double restBefore = Math.Max(
                    0.0,
                    startSeconds - previousEndSeconds);

                timedNotes.Add(new TimedNote
                {
                    RestBefore = restBefore,
                    StartSeconds = startSeconds,
                    EndSeconds = endSeconds,
                    Lyric = note.Lyric
                });

                previousEndSeconds = endSeconds;
            }

            return timedNotes;
        }

        // テンポ変更を考慮してtick位置を秒に変換する
        public double TickToSeconds(int tick)
        {
            double seconds = 0.0;
            int currentTick = 0;
            double currentBpm = _tempos[0].Bpm;

            foreach (var tempo in _tempos)
            {
                if (tempo.Position >= tick)
                {
                    break;
                }

                int deltaTick = tempo.Position - currentTick;

                seconds += deltaTick / (double)TICKS_PER_QUARTER_NOTE * 60.0 / currentBpm;

                currentTick = tempo.Position;
                currentBpm = tempo.Bpm;
            }

            int remainingTick = tick - currentTick;

            seconds += remainingTick / (double)TICKS_PER_QUARTER_NOTE * 60.0 / currentBpm;

            return seconds;
        }
    }
}
