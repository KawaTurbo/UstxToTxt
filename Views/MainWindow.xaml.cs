using Microsoft.Win32;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using UstxToTxt.Models;
using UstxToTxt.Services;

namespace UstxToTxt
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // 読み込んだUSTXデータを保持する
        private UstxData? _ustxData;

        private bool _hasPreview = false;

        public MainWindow()
        {
            InitializeComponent();


            var settings = ((App)Application.Current).Settings;

            PeriodThresholdTextBox.Text =
                settings.PeriodThreshold.ToString(CultureInfo.CurrentCulture);

            SokuonThresholdTextBox.Text =
                settings.SokuonThreshold.ToString(CultureInfo.CurrentCulture);

            ProlongedSoundThresholdTextBox.Text =
                settings.ProlongedSoundThreshold.ToString(CultureInfo.CurrentCulture);
        }

        [GeneratedRegex(@"^\d*\.?\d*$")]
        private static partial Regex NumericRegex();

        private void ThresholdTextBox_PreviewTextInput(object sender, TextCompositionEventArgs e)
        {
            if (sender is not TextBox textBox)
            {
                return;
            }

            string newText = textBox.Text.Remove(
                textBox.SelectionStart,
                textBox.SelectionLength);

            newText = newText.Insert(textBox.SelectionStart, e.Text);

            e.Handled = !NumericRegex().IsMatch(newText);
        }

        private void BrowseUstxButton_Click(object sender, RoutedEventArgs e)
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "USTXファイルを選択",
                Filter = "OpenUtauプロジェクト (*.ustx)|*.ustx|すべてのファイル (*.*)|*.*",
                DefaultExt = ".ustx",
                CheckFileExists = true
            };

            bool? result = openFileDialog.ShowDialog();

            if (result != true)
            {
                return;
            }

            try
            {
                // USTXファイルを読み込む
                var reader = new UstxReader();
                _ustxData = reader.Read(openFileDialog.FileName);

                // ファイルパスを表示する
                UstxFilePathTextBox.Text = openFileDialog.FileName;

                // VoicePartの選択肢を更新する
                var selector = new VoicePartSelector();

                List<VoicePartInfo> voicePartInfos = VoicePartSelector.GetVoicePartInfos(_ustxData);

                VoicePartComboBox.ItemsSource = voicePartInfos;

                if (voicePartInfos.Count > 0)
                {
                    VoicePartComboBox.SelectedIndex = 0;
                }

            }
            catch (Exception ex)
            {
                // 読み込みに失敗した場合は、選択状態をクリアする
                _ustxData = null;
                UstxFilePathTextBox.Clear();
                VoicePartComboBox.ItemsSource = null;

                System.Diagnostics.Debug.WriteLine(ex.ToString());

                MessageBox.Show(
                    $"USTXファイルの読み込みに失敗しました。\n\n{ex.Message}",
                    "読み込みエラー",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void PreviewButton_Click(object sender, RoutedEventArgs e)
        {
            // 閾値を取得する
            bool isProlongedSoundThresholdValid = double.TryParse(
                ProlongedSoundThresholdTextBox.Text,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out double prolongedSoundThreshold);

            bool isSokuonThresholdValid = double.TryParse(
                SokuonThresholdTextBox.Text,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out double sokuonThreshold);

            bool isPeriodThresholdValid = double.TryParse(
                PeriodThresholdTextBox.Text,
                NumberStyles.Float,
                CultureInfo.CurrentCulture,
                out double periodThreshold);

            if (!isProlongedSoundThresholdValid ||
                !isPeriodThresholdValid ||
                !isSokuonThresholdValid ||
                prolongedSoundThreshold < 0 ||
                periodThreshold < 0)
            {
                MessageBox.Show(
                    "閾値には0以上の数値を入力してください。",
                    "入力エラー",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            // 入力された閾値をアプリケーション設定に反映する
            var settings = ((App)Application.Current).Settings;

            settings.SokuonThreshold = sokuonThreshold;
            settings.PeriodThreshold = periodThreshold;
            settings.ProlongedSoundThreshold = prolongedSoundThreshold;

            _hasPreview = false;
            SaveButton.IsEnabled = false;

            // 変換処理を実行してプレビューに表示する
            if (VoicePartComboBox.SelectedItem is VoicePartInfo selectedVoicePart)
            {
                int voicePartIndex = selectedVoicePart.Index;

                // voicePartIndexをNotesExtractorに渡す
                if (_ustxData == null) 
                {
                    return;
                }

                var notes = NotesExtractor.ExtractNotes(_ustxData, voicePartIndex);

                if (notes.Count == 0)
                {
                    PreviewTextBox.Text = "選択されたVoicePartにはノートが含まれていません。";
                    return;
                }

                if (_ustxData.Tempos == null || _ustxData.Tempos.Count == 0)
                {
                    PreviewTextBox.Text = "USTXファイルにテンポ情報が含まれていません。";
                    return;
                }

                var tempoConverter = new TempoConverter(_ustxData.Tempos);

                var timedNotes = tempoConverter.ConvertToTimedNotes(notes);


                
                foreach (var timedNote in timedNotes)
                {
                    System.Diagnostics.Debug.WriteLine(
                        $"RestBefore: {timedNote.RestBefore}, Duration: {timedNote.EndSeconds - timedNote.StartSeconds}, StartSeconds: {timedNote.StartSeconds}, EndSeconds: {timedNote.EndSeconds}, Lyric: {timedNote.Lyric}");
                }
                


                var converter = new TimedNoteToTextConverter(sokuonThreshold, periodThreshold, prolongedSoundThreshold);

                var resultText = converter.Convert(timedNotes);
                PreviewTextBox.Text = resultText;

                var issues = NotesConsistencyChecker.CheckConsistency(timedNotes);

                if (issues.Count > 0)
                {
                    var issuesText = string.Join(
                        "\n",
                        issues.Select(issue => $"{issue.Severity}: {issue.Message}"));
                    MessageBox.Show(
                        $"ノートの整合性チェックで問題が見つかりました。\n\n{issuesText}",
                        "整合性チェック",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }

                _hasPreview = true;
                SaveButton.IsEnabled =
                    !string.IsNullOrWhiteSpace(SaveFilePathTextBox.Text);
            }
        }

        private void BrowseSaveButton_Click(object sender, RoutedEventArgs e)
        {
            var saveFileDialog = new SaveFileDialog
            {
                Title = "保存先を選択",
                Filter = "テキストファイル (*.txt)|*.txt",
                DefaultExt = ".txt",
                AddExtension = true,
                OverwritePrompt = true
            };

            bool? result = saveFileDialog.ShowDialog();

            if (result != true)
            {
                return;
            }

            SaveFilePathTextBox.Text = saveFileDialog.FileName;

            SaveButton.IsEnabled = _hasPreview;
        }

        private void SaveButton_Click(object sender, RoutedEventArgs e)
        {
            string filePath = SaveFilePathTextBox.Text;

            if (!_hasPreview ||
                string.IsNullOrWhiteSpace(filePath))
            {
                return;
            }

            try
            {
                File.WriteAllText(
                    filePath,
                    PreviewTextBox.Text,
                    new UTF8Encoding(false));

                MessageBox.Show(
                    "ファイルを保存しました。",
                    "保存完了",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"ファイルの保存に失敗しました。\n\n{ex.Message}",
                    "保存エラー",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}