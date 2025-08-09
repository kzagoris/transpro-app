using Emgu.CV;
using Emgu.CV.Structure;
using MahApps.Metro.Controls;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;
using Transpro.Models;
using Transpro.ViewModels;
using Microsoft.WindowsAPICodePack.Dialogs;
using Transpro.Segmentation;
using System.Text.RegularExpressions;
using System.Deployment.Application;
using Microsoft.WindowsAPICodePack.Shell;

namespace Transpro
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : MetroWindow
    {
        public static string ImageFileName = string.Empty;

        private Point mouseDragStartPoint;
        private Point scrollStartOffset;
        public static Structures CurrentState;
        internal static readonly MainWindowModel CurrentMainWindowModel = new MainWindowModel();
        private HashSet<int> SelectedWords;
        private int CurrentWord = -1;
        private string DatabaseFolder = string.Empty;
        private DebounceDispatcher debounceTimer = new DebounceDispatcher();
        private bool LoadingCollection = false;


        public MainWindow()
        {
            InitializeComponent();



            DataContext = CurrentMainWindowModel;
            CurrentMainWindowModel.PropertyChanged += CurrentMainWindowModel_PropertyChanged;

            //LoadDatabaseFromFolder(@"C:\Users\kzagoris\Desktop\Database");
            //LoadDatabaseFromFolder(@"E:\Repositories\database");

            //AddControls(CurrentMainWindowModel.WordInfos.ToArray(), Brushes.ForestGreen);

        }

        private void CurrentMainWindowModel_PropertyChanged(object sender, System.ComponentModel.PropertyChangedEventArgs e)
        {
            switch (e.PropertyName)
            {
                case nameof(CurrentMainWindowModel.SelectedDatabaseFile):
                    if (!LoadingCollection)
                        LoadDatabaseFile(CurrentMainWindowModel.SelectedDatabaseFile);
                    break;
                default:
                    break;
            }
        }

        private void InitializeStructures(string TextFileName, string SavedStateFile, Image<Bgra, byte> CurrentOriginalImage)
        {

            SelectedWords = new HashSet<int>();
            CurrentState = File.Exists(SavedStateFile)
                ? new Structures(SavedStateFile, CurrentOriginalImage)
                : new Structures(TextFileName, new List<LineInfo>(), new List<WordInfo>(), CurrentOriginalImage);
            CurrentState.WordRectsChanged += CurrentState_WordRectsChanged;
            CurrentState.TranscriptionChanged += CurrentState_TranscriptionChanged;
            CurrentState.WordUpdated += CurrentState_WordUpdated;
            XYCut.XYCutStagedChanged += XYCut_XYCutStagedChanged;
            XYCut.XYCutValueChanged += XYCut_XYCutValueChanged;
            CurrentMainWindowModel.TextViews = CurrentState.TextViews;
            CurrentMainWindowModel.IsStagedSegmentation = false;
            //CurrentState.UpdateWordInfo(CalculateSegmentationInfo());
            CurrentState.ForceUpdate();
            //var xyCut = new XYCut();
            //xyCut.GetSegments(CurrentBinarizationImage, CurrentState.GetNumberTextLines(), CurrentState.GetNumberWords());

        }

        private void XYCut_XYCutValueChanged(object sender, int e)
        {
            var contentControl = canvasImage?.FindChild<ContentControl>($"control_{e.ToString()}");
            if (contentControl == null) return;
            System.Drawing.Rectangle rect = System.Drawing.Rectangle.Empty;
            switch (CurrentMainWindowModel.CurrentXYCutStage)
            {
                case XYCutStagedState.XYCutStage.Region:
                    rect = XYCut.CurrentState.Region;
                    break;
                case XYCutStagedState.XYCutStage.Line:
                    XYCut.CurrentState.Rows.TryGetValue(e, out rect);
                    break;
                case XYCutStagedState.XYCutStage.Valley:
                    XYCut.CurrentState.Valleys.TryGetValue(e, out var valley);
                    if (valley != null)
                    {
                        rect = XYCut.GetRectFromValley(valley);
                        (contentControl.Content as Rectangle).Stroke = valley.IsCorrect ? WordRectTheme.LockedColor : WordRectTheme.DefaultColor;
                    }
                    break;
            }
            if (rect == System.Drawing.Rectangle.Empty) return;
            Canvas.SetLeft(contentControl, rect.X);
            Canvas.SetTop(contentControl, rect.Y);
            contentControl.Width = rect.Width;
            contentControl.Height = rect.Height;
        }

        private void XYCut_XYCutStagedChanged(object sender, XYCutStagedState e)
        {
            CurrentMainWindowModel.CurrentXYCutStage = e.CurrentStage;
            CurrentMainWindowModel.IsStagedSegmentation = true;
            switch (e.CurrentStage)
            {
                case XYCutStagedState.XYCutStage.Region:
                    CurrentState_WordRectsChanged(this, new List<WordInfo> { new WordInfo
                    {
                        Id = 0,
                        Rect = e.Region,
                        Locked = false
                    } });
                    break;
                case XYCutStagedState.XYCutStage.Line:
                    CurrentState_WordRectsChanged(this,
                        XYCut.CurrentState.Rows.Select(r => new WordInfo
                        {
                            Id = r.Key,
                            Rect = r.Value,
                            Locked = false
                        }
                        ));
                    break;
                case XYCutStagedState.XYCutStage.Valley:
                    CurrentState_WordRectsChanged(this,
                        XYCut.CurrentState.Valleys.Select(r => new WordInfo
                        {
                            Id = r.Key,
                            Rect = XYCut.GetRectFromValley(r.Value),
                            Locked = r.Value.IsCorrect
                        }
                        ));
                    break;
                case XYCutStagedState.XYCutStage.Word:
                    CurrentMainWindowModel.IsStagedSegmentation = false;
                    CurrentState.AddLinesInfo(LineInfo.GetLinesFromRects(XYCut.CurrentState.Rows));
                    CurrentState.UpdateWordInfo(XYCut.CurrentState.Words, false);
                    break;
                default:
                    break;
            }





        }



        private void CurrentState_WordUpdated(object sender, int e)
        {
            if (!CurrentState.Words.TryGetValue(e, out var w)) return;

            var contentControl = canvasImage?.FindChild<ContentControl>($"control_{e.ToString()}");
            Canvas.SetLeft(contentControl, w.Rect.X);
            Canvas.SetTop(contentControl, w.Rect.Y);
            contentControl.Width = w.Rect.Width;
            contentControl.Height = w.Rect.Height;
            (contentControl.Content as Rectangle).Stroke = w.Locked ? WordRectTheme.LockedColor : WordRectTheme.DefaultColor;


        }

        private void CurrentState_TranscriptionChanged(object sender, string[][] transcription)
        {
            bool isFirstInLine = true;
            Transcription_Editor.Document.Blocks.Clear();
            foreach (var line in transcription)
            {
                isFirstInLine = true;
                foreach (var word in line)
                {
                    if (!isFirstInLine)
                        this.Transcription_Editor.AppendText(" ");
                    else
                        isFirstInLine = false;
                    this.Transcription_Editor.AppendText(word);
                }
                this.Transcription_Editor.AppendText("\n");
            }
            CurrentMainWindowModel.TextViews = CurrentState.TextViews;
        }


        private void LoadDatabaseFile(DatabaseFile databaseFile)
        {

            try
            {
                if (CurrentMainWindowModel.SelectedDatabaseFile != databaseFile)
                    CurrentMainWindowModel.SelectedDatabaseFile = databaseFile;
                ImageFileName = databaseFile.FullPath;
                var CurrentOriginalImage = new Image<Bgra, byte>(ImageFileName);
                var textFile = System.IO.Path.Combine(DatabaseFolder, $"{databaseFile.FileName}.txt");
                var saveStateFile = System.IO.Path.Combine(DatabaseFolder, "data", $"{databaseFile.FileName}.json");
                InitializeStructures(textFile, saveStateFile, CurrentOriginalImage);
                UpdateImageUI(databaseFile.FileName);
            }
            catch (Exception ex)
            {

                App.Log.Write(ex);
            }
        }


        private void LoadDatabaseFile(int DatabaseFileIndex)
        {
            if (CurrentMainWindowModel.DatabaseFiles == null) return;
            if (DatabaseFileIndex < 0) return;
            if (DatabaseFileIndex >= CurrentMainWindowModel.DatabaseFiles.Count()) return;
            LoadDatabaseFile(
                CurrentMainWindowModel.DatabaseFiles[DatabaseFileIndex]);

        }
        private void LoadDatabaseFromFolder(string folder)
        {
            try
            {
                var files = new[] { "*.jpg", "*.png", "*.jpeg", "*.bmp" }.SelectMany(x => Directory.GetFiles(folder, x).OrderBy(x => x)).OrderBy(x => x);
                if (!Directory.Exists(System.IO.Path.Combine(folder, "data")))
                    Directory.CreateDirectory(System.IO.Path.Combine(folder, "data"));
                DatabaseFolder = folder;
                var database = files.Select((f, index) => new DatabaseFile
                {
                    Id = index,
                    FullPath = f,
                    Extension = System.IO.Path.GetExtension(f),
                    FileName = System.IO.Path.GetFileNameWithoutExtension(f),
                    FullName = System.IO.Path.GetFileName(f)
                }).ToArray();
                if (database?.Length > 0)
                {
                    CurrentMainWindowModel.DatabaseFiles.Clear();
                    foreach (var d in database)
                        CurrentMainWindowModel.DatabaseFiles.Add(d);
                    LoadDatabaseFile(database[0]);
                }
            }
            catch (Exception ex)
            {

                App.Log.Write(ex);
            }
        }

        private IEnumerable<WordInfo> CalculateSegmentationInfo()
        {
            try
            {
                if (CurrentState.CurrentBinarizationImage == null) return new List<WordInfo>();
                if (CurrentMainWindowModel?.SelectedSegmentation == null) return new List<WordInfo>();
                CurrentMainWindowModel.IsStagedSegmentation = false;
                switch (CurrentMainWindowModel?.SelectedSegmentation?.Id)
                {
                    case 0:
                        var myARLSA = new Segmentation.ARLSA();
                        return WordInfo.GetWordsFromRects(myARLSA.GetSegments(CurrentState.CurrentBinarizationImage,
                             CurrentMainWindowModel.SelectedSegmentationOptions.ARLSA_a,
                             CurrentMainWindowModel.SelectedSegmentationOptions.ARLSA_c,
                             CurrentMainWindowModel.SelectedSegmentationOptions.ARLSA_Th,
                               (int)CurrentMainWindowModel.SelectedSegmentationOptions.FilteringWidth,
                            (int)CurrentMainWindowModel.SelectedSegmentationOptions.FilteringHeight));
                    default:
                    case 1:
                        var pageSegmentation = new Segmentation.MorphologyBased();
                        return WordInfo.GetWordsFromRects(pageSegmentation.GetSegments(CurrentState.CurrentBinarizationImage,
                            (int)CurrentMainWindowModel.SelectedSegmentationOptions.Iterations,
                            (int)CurrentMainWindowModel.SelectedSegmentationOptions.KernelSizeX,
                            (int)CurrentMainWindowModel.SelectedSegmentationOptions.KernelSizeY,
                            (int)CurrentMainWindowModel.SelectedSegmentationOptions.FilteringWidth,
                            (int)CurrentMainWindowModel.SelectedSegmentationOptions.FilteringHeight,
                            CurrentMainWindowModel.SelectedSegmentationOptions.Overlapping));

                    case 2:
                        if (CurrentState.Transcription == null || (CurrentState?.Transcription?.Values?.Count() == 0))
                            return new List<WordInfo>();
                        return XYCut.GetSegments(
                                CurrentState.CurrentBinarizationImage,
                                CurrentState.GetNumberTextLines(),
                                CurrentState.GetCharactersNumber(),
                                (int)CurrentMainWindowModel.SelectedSegmentationOptions.FilteringWidth,
                                (int)CurrentMainWindowModel.SelectedSegmentationOptions.FilteringHeight);
                    case 3:
                        if (CurrentState.Transcription == null || (CurrentState?.Transcription?.Values?.Count() == 0))
                            return new List<WordInfo>();
                        CurrentMainWindowModel.IsStagedSegmentation = true;
                        CurrentMainWindowModel.GuidedResize = true;
                        return WordInfo.GetWordsFromRects(XYCut.GetStagedRegion(
                                CurrentState.CurrentBinarizationImage,
                                (int)CurrentMainWindowModel.SelectedSegmentationOptions.FilteringWidth,
                                (int)CurrentMainWindowModel.SelectedSegmentationOptions.FilteringHeight));
                }
            }
            catch (Exception ex)
            {

                App.Log.Write(ex);
                return Array.Empty<WordInfo>();
            }

        }



        private void UpdateImageUI(string SafeFilename)
        {
            //canvasImage.Children.Clear();
            ImageCentral_old.Source = null;
            textblock_ImageName.Text = SafeFilename;
            ImageCentral.Source = HelperFunctions.ToBitmapSource(CurrentState.CurrentOriginalImage);
            textblock_width.Text = ((BitmapSource)ImageCentral.Source).PixelWidth.ToString();
            textblock_height.Text = ((BitmapSource)ImageCentral.Source).PixelWidth.ToString();
        }







        private void ShowImage(BitmapSource tImage)
        {
            if (tImage != null) ImageCentral.Source = tImage;
        }

        private void CurrentState_WordRectsChanged(object sender, IEnumerable<WordInfo> Words)
        {
            if (!CurrentMainWindowModel.IsStagedSegmentation)
                CurrentMainWindowModel.UpdateWordInfos(Words);
            var itemDesigner = this.FindResource("DesignerItemStyle") as Style;
            canvasImage?.Children.Clear();
            foreach (var w in Words)
            {
                if (w.Rect.Width < 0) continue;

                var wordRect = new System.Windows.Shapes.Rectangle
                {

                    Name = $"Word_{w.Id.ToString()}",
                    StrokeThickness = 1,
                    Tag = w.Id,
                    IsHitTestVisible = false
                };
                wordRect.Stroke = w.Locked ? WordRectTheme.LockedColor : WordRectTheme.DefaultColor;

                var contentControl = new ContentControl
                {
                    Style = itemDesigner,
                    Content = wordRect,
                    Width = w.Rect.Width,
                    Height = w.Rect.Height,
                    Tag = w.Id,
                    Name = $"control_{w.Id.ToString()}",
                };
                Canvas.SetLeft(contentControl, w.Rect.X);
                Canvas.SetTop(contentControl, w.Rect.Y);
                contentControl.PreviewMouseUp += ContentControl_PreviewMouseUp;
                contentControl.PreviewMouseLeftButtonDown += ContentControl_PreviewMouseLeftButtonDown;
                canvasImage.Children.Add(contentControl);
            }
        }

        private void ContentControl_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            var control = sender as ContentControl;
            var id = (int)control.Tag;
            if (CurrentMainWindowModel.IsStagedSegmentation)
            {

            }
            else
            {
                bool isSelected = SelectedWords.Contains(id);
                bool isLocked = CurrentState.IsLocked(id) ?? false;
                if (LockWordToggle.IsChecked == true)
                {
                    bool? lockWord = CurrentState.ToggleLocking(id);
                    if (lockWord == null) return;
                    isLocked = lockWord.Value;

                }
                if (Keyboard.IsKeyDown(Key.LeftCtrl))
                {
                    if (isSelected)
                    {
                        SelectedWords.Remove(id);
                        isSelected = false;
                    }
                    else
                    {
                        SelectedWords.Add(id);
                        isSelected = true;
                    }
                }
                var rect = control.Content as Rectangle;
                rect.Stroke = isSelected ? WordRectTheme.SelectedColor :
                        isLocked ? WordRectTheme.LockedColor : WordRectTheme.DefaultColor;
                SelectWordInRichText(id);
            }
        }

        private void SelectWordInRichText(int WordId)
        {
            var transcription = CurrentState.Words[WordId].Transcription;
            if (transcription == null) return;

            var textRange = Transcription_Editor.Selection;
            Transcription_Editor.SelectAll();
            textRange.ApplyPropertyValue(TextElement.BackgroundProperty,
        Brushes.Transparent);
            var wordRanges = GetAllWordRanges(Transcription_Editor.Document);
            foreach (var w in wordRanges)
            {
                if (w.Text == transcription.Text)
                {
                    w.ApplyPropertyValue(TextElement.BackgroundProperty, Brushes.LightYellow);
                }
            }



            //    textRange.ApplyPropertyValue(TextElement.FontWeightProperty,
            //FontWeights.Bold);
        }

        private static TextPointer GetPoint(TextPointer start, int x)
        {
            var ret = start;
            var i = 0;
            while (i < x && ret != null)
            {
                if (ret.GetPointerContext(LogicalDirection.Backward) ==
        TextPointerContext.Text ||
                    ret.GetPointerContext(LogicalDirection.Backward) ==
        TextPointerContext.None)
                    i++;
                if (ret.GetPositionAtOffset(1,
        LogicalDirection.Forward) == null)
                    return ret;
                ret = ret.GetPositionAtOffset(1,
        LogicalDirection.Forward);
            }
            return ret;
        }

        public static IEnumerable<TextRange> GetAllWordRanges(FlowDocument document)
        {
            string pattern = @"[^\W\d](\w|[-']{1,2}(?=\w))*";
            TextPointer pointer = document.ContentStart;
            while (pointer != null)
            {
                if (pointer.GetPointerContext(LogicalDirection.Forward) == TextPointerContext.Text)
                {
                    string textRun = pointer.GetTextInRun(LogicalDirection.Forward);
                    MatchCollection matches = Regex.Matches(textRun, pattern);
                    foreach (Match match in matches)
                    {
                        int startIndex = match.Index;
                        int length = match.Length;
                        TextPointer start = pointer.GetPositionAtOffset(startIndex);
                        TextPointer end = start.GetPositionAtOffset(length);
                        yield return new TextRange(start, end);
                    }
                }

                pointer = pointer.GetNextContextPosition(LogicalDirection.Forward);
            }
        }





        private void ContentControl_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            foreach (var child in canvasImage.Children)
                Selector.SetIsSelected(child as ContentControl, false);

            Selector.SetIsSelected(sender as ContentControl, true);
            if (!CurrentMainWindowModel.IsStagedSegmentation)
                CurrentWord = (int)(((sender as ContentControl)?.Content as Rectangle)?.Tag ?? -1);
        }

        private void ImageCentral_MouseWheel(object sender, MouseWheelEventArgs e)
        {
            if (Keyboard.IsKeyDown(Key.LeftCtrl) || Keyboard.IsKeyDown(Key.RightCtrl))
            {
                double v = ZoomSlider.SmallChange;
                ZoomSlider.Value = e.Delta > 0 ? ZoomSlider.Value + v : ZoomSlider.Value - v;
            }
        }

        private void ContentControl_MouseDown(object sender, MouseButtonEventArgs e)
        {

        }

        private void ImageCentral_MouseMove(object sender, MouseEventArgs e)
        {
            if (ImageCentral.IsMouseCaptured)
            {
                // Get the new mouse position.
                Point mouseDragCurrentPoint = e.GetPosition(this);

                // Determine the new amount to scroll.
                var delta = new Point(
                    (mouseDragCurrentPoint.X > mouseDragStartPoint.X)
                        ? -(mouseDragCurrentPoint.X - mouseDragStartPoint.X)
                        : (mouseDragStartPoint.X - mouseDragCurrentPoint.X),
                    (mouseDragCurrentPoint.Y > mouseDragStartPoint.Y)
                        ? -(mouseDragCurrentPoint.Y - mouseDragStartPoint.Y)
                        : (mouseDragStartPoint.Y - mouseDragCurrentPoint.Y));

                // Scroll to the new position.
                myScrollViewer.ScrollToHorizontalOffset(scrollStartOffset.X + delta.X);
                myScrollViewer.ScrollToVerticalOffset(scrollStartOffset.Y + delta.Y);
            }
        }

        private void ImageCentral_MouseUp(object sender, MouseButtonEventArgs e)
        {
            if (ImageCentral.IsMouseCaptured)
            {
                Cursor = Cursors.Arrow;
                ImageCentral.ReleaseMouseCapture();
            }
        }

        private void Image1_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            mouseDragStartPoint = e.GetPosition(this);
            scrollStartOffset.X = myScrollViewer.HorizontalOffset;
            scrollStartOffset.Y = myScrollViewer.VerticalOffset;

            // Update the cursor if scrolling is possible
            Cursor = (myScrollViewer.ExtentWidth > myScrollViewer.ViewportWidth) ||
                     (myScrollViewer.ExtentHeight > myScrollViewer.ViewportHeight)
                ? Cursors.ScrollAll
                : Cursors.Arrow;
            ImageCentral.CaptureMouse();
        }

        private void Slider_results_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            //if (Results != null || statusBar_FilterResults.Visibility == Visibility.Visible)
            //{
            //    canvasImage.Children.Clear();

            //    addResultsRects(canvasImage, Percent: (float)(slider_results.Value / 3));
            //}
        }
        private void Slider_plus_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            double nvalue = ZoomSlider.Value + ZoomSlider.SmallChange;
            ZoomSlider.Value = (nvalue < ZoomSlider.Maximum) ? nvalue : ZoomSlider.Maximum;
        }

        private void Slider_minus_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            double nvalue = ZoomSlider.Value - ZoomSlider.SmallChange;
            ZoomSlider.Value = (nvalue > ZoomSlider.Minimum) ? nvalue : ZoomSlider.Minimum;
        }

        private void ShowBinaryImageToggleButton_IsCheckedChange(object sender, RoutedEventArgs e)
        {
            if (CurrentState.CurrentOriginalImage == null || CurrentState.CurrentBinarizationImage == null) return;
            var imageToShow = (sender as System.Windows.Controls.Primitives.ToggleButton).IsChecked ?? false
                ? CurrentState.CurrentBinarizationImage.Convert<Bgra, byte>()
                : CurrentState.CurrentOriginalImage;
            ImageCentral.Source = HelperFunctions.ToBitmapSource(imageToShow);


        }

        private void SliderPLAValueChange(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!(e.Source as Slider).IsLoaded) return;
            int timer = CurrentMainWindowModel?.SelectedSegmentation?.Id != 1 ? 1000 : 10;
            bool isSegmentedSegmentation = CurrentMainWindowModel?.SelectedSegmentation?.Id == 3;
            if (CurrentState != null && KernelSizeY != null && FilteringHeight != null && FilteringWidth != null)
            {
                debounceTimer.Debounce(timer, p => CurrentState.UpdateWordInfo(CalculateSegmentationInfo(), isSegmentedSegmentation));
            }
        }

        private void MergeWordButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentMainWindowModel.IsStagedSegmentation)
                return;
            CurrentState?.MergeWords(this.SelectedWords);
            SelectedWords?.Clear();
        }

        private void DeleteWordButton_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (CurrentMainWindowModel.IsStagedSegmentation)
                    return;
                if (SelectedWords?.Count == 0)
                {
                    if (CurrentWord >= 0)
                    {
                        CurrentState.DeleteWords(new int[] { CurrentWord });
                        CurrentWord = -1;
                    }
                }
                else
                {
                    CurrentState?.DeleteWords(this.SelectedWords);
                    SelectedWords?.Clear();
                }
            }
            catch (Exception ex)
            {
                App.Log.Write(ex);
            }
            finally
            {
                SelectedWords?.Clear();
            }

        }

        private void MetroWindow_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Delete)
            {
                DeleteWordButton_Click(sender, null);
            }
            if (e.Key == Key.Space && Keyboard.IsKeyDown(Key.LeftCtrl))
            {
                MergeWordButton_Click(sender, null);
            }
        }

        private void MatchTextButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentState?.MatchText();
            TextOverlayToggleButton.IsChecked = true;
        }

        private void LoadDatabase_Click(object sender, RoutedEventArgs e)
        {
            using var dialog = new CommonOpenFileDialog
            {
                IsFolderPicker = true
            };
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                LoadingCollection = true;
                LoadDatabaseFromFolder(dialog.FileName);
                LoadingCollection = false;
            }
        }



        private void PreviousDocumentButton_Click(object sender, RoutedEventArgs e)
        {
            var database = CurrentMainWindowModel.SelectedDatabaseFile;
            if (database == null) return;
            //var saveStateFile = System.IO.Path.Combine(DatabaseFolder, "data", $"{database.FileName}.json");
            //CurrentState.SaveState(saveStateFile);

            LoadDatabaseFile(database.Id - 1);
        }

        private void NextDocumentButton_Click(object sender, RoutedEventArgs e)
        {
            var database = CurrentMainWindowModel.SelectedDatabaseFile;
            if (database == null) return;
            //var saveStateFile = System.IO.Path.Combine(DatabaseFolder, "data", $"{database.FileName}.json");
            //CurrentState.SaveState(saveStateFile);
            LoadDatabaseFile(database.Id + 1);
        }

        private void ReloadDocumentButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentMainWindowModel.SelectedDatabaseFile == null) return;
            LoadDatabaseFile(CurrentMainWindowModel.SelectedDatabaseFile);
        }

        private void SaveStateButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentMainWindowModel.SelectedDatabaseFile == null) return;
            var saveStateFile = System.IO.Path.Combine(DatabaseFolder, "data", $"{CurrentMainWindowModel.SelectedDatabaseFile.FileName}.json");
            CurrentState.SaveState(saveStateFile);
        }

        private void SegmentationButton_Click(object sender, RoutedEventArgs e)
        {
            bool isSegmentedSegmentation = CurrentMainWindowModel?.SelectedSegmentation?.Id == 3;
            CurrentState.UpdateWordInfo(CalculateSegmentationInfo(), isSegmentedSegmentation);
        }

        private void Transcription_Editor_TextChanged(object sender, TextChangedEventArgs e)
        {
            debounceTimer.Debounce(500, p =>
            {

                string myText = Transcription_Editor.Text;
                string[] lines = myText.Split(new string[] { System.Environment.NewLine }, StringSplitOptions.None).Where(l => l.Length != 0).ToArray();
                CurrentState.LoadTranscription(lines);
            });

        }

        private void AddRectButton_Click(object sender, RoutedEventArgs e)
        {
            if (CurrentMainWindowModel.IsStagedSegmentation)
                return;
            CurrentState.AddWordRect();
        }

        private void ExtractToPageFormat(object sender, RoutedEventArgs e)
        {
            using var dialog = new CommonOpenFileDialog
            {
                IsFolderPicker = true,
                Title = "Select Folder for Page"
            };
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                foreach (var doc in CurrentMainWindowModel.DatabaseFiles)
                {
                    using var img = System.Drawing.Image.FromFile(doc.FullPath);
                    string pageFileName = System.IO.Path.Combine(dialog.FileName, $"{doc.FileName}.xml");
                    var saveStateFile = System.IO.Path.Combine(DatabaseFolder, "data", $"{doc.FileName}.json");
                    var state = DocumentState.Load(saveStateFile);
                    state.Save(saveStateFile);
                    var page = PAGE.PageConverters.Convert(state, doc.FullName, new System.Drawing.Size(img.Width, img.Height));

                    PAGE.PageConverters.SerializeToXML(page, pageFileName);
                }
            }

        }

        private void StagedSegmentationButton_Click(object sender, RoutedEventArgs e)
        {
            switch (XYCut.CurrentState.CurrentStage)
            {
                case XYCutStagedState.XYCutStage.Region:
                    XYCut.GetStagedRows(
                        CurrentState.GetNumberTextLines());
                    break;
                case XYCutStagedState.XYCutStage.Line:
                    XYCut.GetStagedValleys(CurrentState.GetCharactersNumber());
                    break;
                case XYCutStagedState.XYCutStage.Valley:
                    XYCut.GetStagedWords();
                    break;
                case XYCutStagedState.XYCutStage.Word:
                default:
                    break;
            }

        }

        private void CancelSegmentationButton_Click(object sender, RoutedEventArgs e)
        {
            CurrentMainWindowModel.IsStagedSegmentation = false;
            CurrentState.ForceUpdate();
        }

        private void FilePAGEExportButton_Click(object sender, RoutedEventArgs e)
        {
            using var saveFileDialog = new CommonSaveFileDialog
            {
                Title = "Extract to PAGE File"
            };
            saveFileDialog.AlwaysAppendDefaultExtension = true;
            saveFileDialog.Filters.Add(new CommonFileDialogFilter("PAGE XML Files(*.xml)", ".xml"));
            saveFileDialog.DefaultFileName = $"{CurrentMainWindowModel.SelectedDatabaseFile.FileName}.xml";
            //saveFileDialog.SetSaveAsItem(ShellFile.FromFilePath(System.IO.Path.Combine(DatabaseFolder, $"{CurrentMainWindowModel.SelectedDatabaseFile.FileName}.xml")));
            if (saveFileDialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                var page = PAGE.PageConverters.Convert(
                    CurrentState.CurrentSavedState,
                    CurrentMainWindowModel.SelectedDatabaseFile.FullName,
                    CurrentState.CurrentOriginalImage.Size
                    );
                PAGE.PageConverters.SerializeToXML(page, saveFileDialog.FileName);
            }
        }

        private void ExtractSolutionToPageFormatMenu_Click(object sender, RoutedEventArgs e)
        {
            using var dialog = new CommonOpenFileDialog
            {
                IsFolderPicker = true,
                Title = "Select Folder for Page"
            };
            if (dialog.ShowDialog() == CommonFileDialogResult.Ok)
            {
                foreach (var doc in CurrentMainWindowModel.DatabaseFiles)
                {
                    try
                    {
                        using var img = System.Drawing.Image.FromFile(doc.FullPath);
                        string pageFileName = System.IO.Path.Combine(dialog.FileName, $"{doc.FileName}.xml");
                        var saveStateFile = System.IO.Path.Combine(DatabaseFolder, "data", $"{doc.FileName}.json");
                        if (!File.Exists(saveStateFile)) continue;
                        var page = PAGE.PageConverters.Convert(DocumentState.Load(saveStateFile), doc.FullName, new System.Drawing.Size(img.Width, img.Height));
                        PAGE.PageConverters.SerializeToXML(page, pageFileName);
                    }
                    catch (Exception ex)
                    {
                        App.Log.Write(ex);
                        continue;
                    }

                }
            }

        }

        private void QuitAppMenu_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }
    }
}
