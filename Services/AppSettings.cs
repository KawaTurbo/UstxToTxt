using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;

namespace UstxToTxt.Services
{
    public class AppSettings
    {
        private readonly string _settingsFilePath;

        public double SokuonThreshold { get; set; } = 0.4;
        public double PeriodThreshold { get; set; } = 0.8;
        public double ProlongedSoundThreshold { get; set; } = 0.3;

        public AppSettings()
        {
            _settingsFilePath = Path.Combine(
                AppContext.BaseDirectory,
                "settings.txt");
        }


        // 設定ファイルが存在しない場合や値が不正な場合にも、
        // 初期値を維持してアプリを起動できるようにする。
        public void Load()
        {
            if (!File.Exists(_settingsFilePath))
            {
                return;
            }

            foreach (string line in File.ReadAllLines(_settingsFilePath))
            {
                string[] parts = line.Split('=', 2);

                if (parts.Length != 2)
                {
                    continue;
                }

                if (!double.TryParse(
                    parts[1],
                    NumberStyles.Float,
                    CultureInfo.InvariantCulture,
                    out double value))
                {
                    continue;
                }

                switch (parts[0])
                {
                    case "SokuonThreshold":
                        if (value >= 0)
                        {
                            SokuonThreshold = value;
                        }
                        break;

                    case "PeriodThreshold":
                        if (value >= 0)
                        {
                            PeriodThreshold = value;
                        }
                        break;

                    case "ProlongedSoundThreshold":
                        if (value >= 0)
                        {
                            ProlongedSoundThreshold = value;
                        }
                        break;
                }
            }
        }

        // 数値をカルチャに依存しない形式で保存し、
        // 別の環境でも同じ設定値を読み込めるようにする。
        public void Save()
        {
            string[] lines =
            {
                $"SokuonThreshold={SokuonThreshold.ToString(CultureInfo.InvariantCulture)}",
                $"PeriodThreshold={PeriodThreshold.ToString(CultureInfo.InvariantCulture)}",
                $"ProlongedSoundThreshold={ProlongedSoundThreshold.ToString(CultureInfo.InvariantCulture)}"
            };

            File.WriteAllLines(_settingsFilePath, lines);
        }
    }
}
