using System;
using System.Collections.Generic;
using System.Text;
using UstxToTxt.Models;

namespace UstxToTxt.Services
{
    // GUIとコンソールの両方で利用するVoicePartの表示情報
    internal class VoicePartInfo
    {
        public int Index { get; set; }
        public int TrackNo { get; set; }
        public string TrackName { get; set; } = "";
        public string PartName { get; set; } = "";
        public string Preview { get; set; } = "";
    }

    class VoicePartSelector
    {
        private const int PREVIEW_LENGTH = 15;

        // VoicePartとTrackの対応関係を表示し、各Partを識別しやすくする
        public static List<VoicePartInfo> GetVoicePartInfos(UstxData ustxData)
        {
            var voicePartInfos = new List<VoicePartInfo>();

            if (ustxData.VoiceParts == null)
            {
                return voicePartInfos;
            }

            for (int i = 0; i < ustxData.VoiceParts.Count; i++)
            {
                var voicePart = ustxData.VoiceParts[i];

                string trackName = "Unknown";

                if (ustxData.Tracks != null &&
                    voicePart.TrackNo >= 0 &&
                    voicePart.TrackNo < ustxData.Tracks.Count)
                {
                    trackName = ustxData.Tracks[voicePart.TrackNo]
                        .TrackName ?? "Unknown";
                }

                string lyrics = string.Join(
                    "",
                    voicePart.Notes?
                        .Select(note => note.Lyric ?? "")
                    ?? Enumerable.Empty<string>());

                string preview = lyrics.Length > PREVIEW_LENGTH
                    ? lyrics.Substring(0, PREVIEW_LENGTH) + "..."
                    : lyrics;

                voicePartInfos.Add(new VoicePartInfo
                {
                    Index = i,
                    TrackNo = voicePart.TrackNo,
                    TrackName = trackName,
                    PartName = voicePart.Name ?? "Unnamed",
                    Preview = preview
                });
            }

            return voicePartInfos;
        }
    }
}

