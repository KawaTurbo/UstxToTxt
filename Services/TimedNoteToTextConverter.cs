using System;
using System.Collections.Generic;
using System.Text;

namespace UstxToTxt.Services
{
    class TimedNoteToTextConverter(
        double sokuonThreshold,
        double periodThreshold,
        double prolongedSoundThreshold)
    {
        private readonly double _sokuonThreshold = sokuonThreshold;
        private readonly double _periodThreshold = periodThreshold;
        private readonly double _prolongedSoundThreshold = prolongedSoundThreshold;

        public string Convert(List<TimedNote> notes)
        {
            var builder = new StringBuilder();

            foreach (var (index, note) in notes.Index())
            {
                // 初めのノートだけは休符の長さに応じた句読点を付けない
                if (index > 0)
                {
                    builder.Append(GetPunctuation(note.RestBefore));
                }
                builder.Append(GetNoteText(note));
            }

            builder.Append('。');

            return builder.ToString();
        }

        // 休符の長さに応じて句読点を決定する
        private string GetPunctuation(double restBefore)
        {
            if (restBefore >= _periodThreshold)
            {
                return "。\n";
            }

            if (restBefore >= _sokuonThreshold)
            {
                return "っ";
            }

            return string.Empty;
        }

        private string GetNoteText(TimedNote note)
        {
            if (note.Lyric == "+")
            {
                return "ー";
            }

            if (ShouldAppendProlongedSound(note.EndSeconds - note.StartSeconds))
            {
                return note.Lyric + "ー";
            }

            return note.Lyric;
        }

        // ノートの長さに応じて伸ばし棒を付けるか判定する
        private bool ShouldAppendProlongedSound(double duration)
        {
            return duration >= _prolongedSoundThreshold;
        }
    }
}

