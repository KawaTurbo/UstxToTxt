using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UstxToTxt.Models;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace UstxToTxt.Services
{
    internal class NotesExtractor
    {
        public class NoteEvent
        {
            public int StartTick { get; set; }
            public int EndTick { get; set; }
            public int Duration { get; set; }
            public int Tone { get; set; }
            public string Lyric { get; set; } = "";
        }

        public static List<NoteEvent> ExtractNotes(UstxData ustxData, int voicePartIndex)
        {
            var notes = new List<NoteEvent>();
            if (ustxData.VoiceParts == null || voicePartIndex < 0 || voicePartIndex >= ustxData.VoiceParts.Count)
            {
                return notes;
            }
            var voicePart = ustxData.VoiceParts[voicePartIndex];
            if (voicePart.Notes == null)
            {
                return notes;
            }
            foreach (var note in voicePart.Notes)
            {
                int startTick = note.Position;
                int duration = note.Duration;
                int endTick = startTick + duration;
                notes.Add(new NoteEvent
                {
                    StartTick = startTick,
                    EndTick = endTick,
                    Duration = duration,
                    Tone = note.Tone,
                    Lyric = note.Lyric ?? ""
                });
            }
            return notes
                .OrderBy(note => note.StartTick)
                .ToList();
        }
    }
}