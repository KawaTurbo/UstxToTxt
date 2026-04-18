using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;
using static Kawa_Turbo.myapp.NormalizedUstxData.NormalizedTrack;
using static Kawa_Turbo.myapp.RawVoicePart;

namespace Kawa_Turbo.myapp
{
    public class UstxData
    {
        [YamlMember(Alias = "name")]
        public string? Name { get; set; }
        [YamlMember(Alias = "comment")]
        public string? Comment { get; set; }
        [YamlMember(Alias = "output_dir")]
        public string? OutputDir { get; set; }
        [YamlMember(Alias = "cache_dir")]
        public string? CacheDir { get; set; }
        [YamlMember(Alias = "ustx_version")]
        public string? UstxVersion { get; set; }
        [YamlMember(Alias = "resolution")]
        public int Resolution { get; set; }
        [YamlMember(Alias = "bpm")]
        public double Bpm { get; set; }
        [YamlMember(Alias = "beat_per_bar")]
        public int BeatPerBar { get; set; }
        [YamlMember(Alias = "beat_unit")]
        public int BeatUnit { get; set; }
        [YamlMember(Alias = "expressions")]
        public Dictionary<string, ExpressionDescriptor>? Expressions { get; set; }
        [YamlMember(Alias = "exp_selectors")]
        public List<string>? ExpSelectors { get; set; }
        [YamlMember(Alias = "exp_primary")]
        public int ExpPrimary { get; set; }
        [YamlMember(Alias = "exp_secondary")]
        public int ExpSecondary { get; set; }
        [YamlMember(Alias = "key")]
        public int Key { get; set; }
        [YamlMember(Alias = "time_signatures")]
        public List<TimeSignature>? TimeSignatures { get; set; }
        [YamlMember(Alias = "tempos")]
        public List<Tempo>? Tempos { get; set; }
        [YamlMember(Alias = "tracks")]
        public List<Track>? Tracks { get; set; }
        [YamlMember(Alias = "voice_parts")]
        public List<VoicePart>? VoiceParts { get; set; }
        [YamlMember(Alias = "wave_parts")]
        public List<WavePart>? WaveParts { get; set; }

        public class ExpressionDescriptor
        {
            [YamlMember(Alias = "name")]
            public string? Name { get; set; }
            [YamlMember(Alias = "abbr")]
            public string? Abbr { get; set; }
            [YamlMember(Alias = "type")]
            public string? Type { get; set; }
            [YamlMember(Alias = "min")]
            public float Min { get; set; }
            [YamlMember(Alias = "max")]
            public float Max { get; set; }
            [YamlMember(Alias = "default_value")]
            public float DefaultValue { get; set; }
            [YamlMember(Alias = "is_flag")]
            public bool IsFlag { get; set; }
            [YamlMember(Alias = "flag")]
            public string? Flag { get; set; }
            [YamlMember(Alias = "options")]
            public List<string>? Options { get; set; }
        }

        public class TimeSignature
        {
            [YamlMember(Alias = "bar_position")]
            public int BarPosition { get; set; }
            [YamlMember(Alias = "beat_per_bar")]
            public int BeatPerBar { get; set; }
            [YamlMember(Alias = "beat_unit")]
            public int BeatUnit { get; set; }
        }

        public class Tempo
        {
            [YamlMember(Alias = "position")]
            public int Position { get; set; }
            [YamlMember(Alias = "bpm")]
            public double Bpm { get; set; }
        }

        public class Track
        {
            [YamlMember(Alias = "singer")]
            public string? Singer { get; set; }
            [YamlMember(Alias = "phonemizer")]
            public string? Phonemizer { get; set; }
            [YamlMember(Alias = "renderer_settings")]
            public Dictionary<string, string>? RendererSettings { get; set; }
            [YamlMember(Alias = "track_name")]
            public string? TrackName { get; set; }
            [YamlMember(Alias = "track_color")]
            public string? TrackColor { get; set; }
            [YamlMember(Alias = "mute")]
            public bool Mute { get; set; }
            [YamlMember(Alias = "solo")]
            public bool Solo { get; set; }
            [YamlMember(Alias = "volume")]
            public double Volume { get; set; }
            [YamlMember(Alias = "pan")]
            public double Pan { get; set; }
            [YamlMember(Alias = "track_expressions")]
            public List<string>? TrackExpressions { get; set; }
            [YamlMember(Alias = "voice_color_names")]
            public List<string>? VoiceColorNames { get; set; }
        }

        public class VoicePart
        {
            [YamlMember(Alias = "duration")]
            public int Duration { get; set; }
            [YamlMember(Alias = "name")]
            public string? Name { get; set; }
            [YamlMember(Alias = "comment")]
            public string? Comment { get; set; }
            [YamlMember(Alias = "track_no")]
            public int TrackNo { get; set; }
            [YamlMember(Alias = "position")]
            public int Position { get; set; }
            [YamlMember(Alias = "notes")]
            public List<Note>? Notes { get; set; }
            [YamlMember(Alias = "curves")]
            public List<Curve>? Curves { get; set; }

            public class Note
            {
                [YamlMember(Alias = "position")]
                public int Position { get; set; }
                [YamlMember(Alias = "duration")]
                public int Duration { get; set; }
                [YamlMember(Alias = "tone")]
                public int Tone { get; set; }
                [YamlMember(Alias = "lyric")]
                public string? Lyric { get; set; }
                [YamlMember(Alias = "pitch")]
                public UPitch? Pitch { get; set; }
                [YamlMember(Alias = "vibrato")]
                public UVibrato? Vibrato { get; set; }
                [YamlMember(Alias = "phoneme_expressions")]
                public List<string>? PhonemeExpressions { get; set; }
                [YamlMember(Alias = "phoneme_overrides")]
                public List<string>? PhonemeOverrides { get; set; }

                public class UPitch
                {
                    [YamlMember(Alias = "data")]
                    public List<PitchPoint>? Data { get; set; }
                    [YamlMember(Alias = "snap_first")]
                    public bool SnapFirst { get; set; }

                    public class PitchPoint
                    {
                        [YamlMember(Alias = "x")]
                        public int X { get; set; }
                        [YamlMember(Alias = "y")]
                        public int Y { get; set; }
                        [YamlMember(Alias = "shape")]
                        public string? Shape { get; set; }
                    }
                }

                public class UVibrato
                {
                    [YamlMember(Alias = "length")]
                    public float Length { get; set; }
                    [YamlMember(Alias = "period")]
                    public float Period { get; set; }
                    [YamlMember(Alias = "depth")]
                    public float Depth { get; set; }
                    [YamlMember(Alias = "in")]
                    public float In { get; set; }
                    [YamlMember(Alias = "out")]
                    public float Out { get; set; }
                    [YamlMember(Alias = "shift")]
                    public float Shift { get; set; }
                    [YamlMember(Alias = "drift")]
                    public float Drift { get; set; }
                    [YamlMember(Alias = "vol_link")]
                    public float VolLink { get; set; }
                }

                public class UPhonemeExpressions
                {
                    [YamlMember(Alias = "_value")]
                    public float Value_ { get; set; }
                    [YamlMember(Alias = "index")]
                    public int? Index { get; set; }
                    [YamlMember(Alias = "abbr")]
                    public string? Abbr { get; set; }
                    [YamlMember(Alias = "value")]
                    public float Value { get; set; }
                }

                public class UPhonemeOverrides
                {
                    [YamlMember(Alias = "index")]
                    public int Index { get; set; }
                    [YamlMember(Alias = "phoneme")]
                    public string? Phoneme { get; set; }
                    [YamlMember(Alias = "offset")]
                    public int? Offset { get; set; }
                    [YamlMember(Alias = "preutterDelta")]
                    public float? PreutterDelta { get; set; }
                    [YamlMember(Alias = "overlapDelta")]
                    public float? OverlapDelta { get; set; }
                }
            }

            public class Curve
            {
                [YamlMember(Alias = "xs")]
                public List<int>? Xs { get; set; }
                [YamlMember(Alias = "ys")]
                public List<int>? Ys { get; set; }
                [YamlMember(Alias = "abbr")]
                public string? Abbr { get; set; }
            }
        }

        public class WavePart
        {
            [YamlMember(Alias = "name")]
            public string? Name { get; set; }
            [YamlMember(Alias = "comment")]
            public string? Comment { get; set; }
            [YamlMember(Alias = "track_no")]
            public int TrackNo { get; set; }
            [YamlMember(Alias = "position")]
            public int Position { get; set; }
            [YamlMember(Alias = "relative_path")]
            public string? RelativePath { get; set; }
            [YamlMember(Alias = "file_duration_ms")]
            public double FileDurationMs { get; set; }
            [YamlMember(Alias = "skip_ms")]
            public double SkipMs { get; set; }
            [YamlMember(Alias = "trim_ms")]
            public double TrimMs { get; set; }
        }

        public NormalizedUstxData Normalize() 
        {
            int TrackCount = Tracks.Count;
            var normalizedUstxData = new NormalizedUstxData();
            normalizedUstxData.NormalizedTracks = new NormalizedUstxData.NormalizedTrack[TrackCount];

            for (int i = 0; i < TrackCount; i++) {
                var normalizedTrack = new NormalizedUstxData.NormalizedTrack();
                normalizedTrack.TrackNo = i;
                normalizedTrack.TrackName = Tracks[i].TrackName;
                normalizedTrack.SingerName = Tracks[i].Singer;
                normalizedTrack.NormalizedMusicalEvents = new List<NormalizedMusicalEvent>();
                normalizedUstxData.NormalizedTracks[i] = normalizedTrack;
            }

            foreach (var part in VoiceParts)    //VoicePartsはnullにならず空配列 そのときループは実行されずスキップされる
            {

                var rawVoiceParts = new List<RawVoicePart>();

                var rawVoicePart = new RawVoicePart();
                rawVoicePart.TrackNo = part.TrackNo;
                rawVoicePart.RawMusicalEvents = new List<RawMusicalEvent>();

                for (int i = 0; i < part.Notes.Count; i++)
                {

                    if (i > 0)
                    {
                        var rawRest = new RawMusicalEvent();

                        int previousRestPosition = part.Notes[i - 1].Position + part.Notes[i - 1].Duration + part.Position;
                        int previousRestDurationTicks = part.Notes[i].Position
                                                            - (part.Notes[i - 1].Position + part.Notes[i - 1].Duration);

                        rawRest.Type = RawMusicalEvent.MusicalEventType.Rest;
                        rawRest.Position = previousRestPosition;
                        rawRest.DurationTicks = previousRestDurationTicks;

                        rawVoicePart.RawMusicalEvents.Add(rawRest);
                    }

                    var rawNote = new RawMusicalEvent();

                    int notePosition = part.Notes[i].Position + part.Position;
                    int noteDurationTicks = part.Notes[i].Duration;

                    rawNote.Type = RawMusicalEvent.MusicalEventType.Note;
                    rawNote.Position = notePosition;
                    rawNote.DurationTicks = noteDurationTicks;
                    rawNote.Lyric = part.Notes[i].Lyric;

                    rawVoicePart.RawMusicalEvents.Add(rawNote);

                }

                /*
                var results = part.Notes
                                .Where(n => Tempos[z].Position <= n.Position + part.Position 
                                            && n.Position + part.Position < Tempos[z+1].Position)
                                .ToArray();

                for (var i = 0; i < results.Length; i++)
                {
                    double tickPerSecond = Resolution / Tempos[z].Bpm * 60;
                    int noteDurationTicks = part.Notes[i].Duration;
                    int previousRestDurationTicks = i - 1 >= 0        //i-1が負にならないときは休符長さを計算
                                                    ? part.Notes[i].Position
                                                        - (part.Notes[i - 1].Position + part.Notes[i - 1].Duration)
                                                    : 0;            //i-1が負のときは0

                
                }
                */

            }



            return normalizedUstxData;
        }
    }

    public class NormalizedUstxData
    {
        public NormalizedTrack[]? NormalizedTracks { get; set; }

        public class NormalizedTrack
        {
            public int TrackNo { get; set; }
            public string? TrackName { get; set; }
            public string? SingerName { get; set; }
            public List<NormalizedMusicalEvent>? NormalizedMusicalEvents { get; set; }

            public class NormalizedMusicalEvent
            {
                public double PrevRestDurationSeconds { get; set; }
                public double NoteDurationSeconds { get; set; }
                public string? Lyric { get; set; }
                public NormalizedMusicalEvent(double prevRestDurationSeconds, double noteDurationSeconds, string? lyric)
                {
                    PrevRestDurationSeconds = prevRestDurationSeconds;
                    NoteDurationSeconds = noteDurationSeconds;
                    Lyric = lyric;
                }
            }
        }
    }

    public class RawVoicePart
    {
        public int TrackNo { get; set; }
        public List<RawMusicalEvent>? RawMusicalEvents { get; set; }

        public class RawMusicalEvent
        {
            public MusicalEventType Type { get; set; }
            public int Position { get; set; }
            public int DurationTicks { get; set; }
            public string? Lyric { get; set; }

            public enum MusicalEventType { Note, Rest }
        }
    }
    

    class Program
    {
        public static void Main()
        {
            string path = @"C:\Users\kawam\source\repos\ustx2txt_C#\ustx2txt_C#\piyo.yaml";
            if (File.Exists(path))
            {
                string content = File.ReadAllText(path);
                Console.WriteLine(content);
                var deserializer = new DeserializerBuilder()
                                .IgnoreUnmatchedProperties()
                                .Build();
                var project = deserializer.Deserialize<UstxData>(content);
                Console.WriteLine($"プロジェクト名: {project.Name}");
                Console.WriteLine($"BPM: {project.Bpm}");
                Console.WriteLine($"解像度: {project.Resolution}");
                Console.WriteLine($"トラック数: {project.Tracks?.Count}");
                foreach (var track in project.Tracks)
                {
                    Console.WriteLine($"----------------");
                    Console.WriteLine($"トラック名: {track.TrackName}");

                    //                    foreach (var note in track.Notes)
                    //                    {
                    //                        Console.WriteLine($"  ♪ {note.Lyric} (音程: {note.Tone})");
                    //                    }
                }
            }
        }
    }
}