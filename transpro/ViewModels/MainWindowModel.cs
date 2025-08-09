using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using Transpro.Models;

namespace Transpro.ViewModels
{
    internal class MainWindowModel : DependencyObject, INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged;

        public ObservableCollection<WordInfo> WordInfos
        {
            get => wordInfos;
            set
            {
                wordInfos = value;
                NotifyPropertyChanged(nameof(WordInfos));
            }
        }

        public ObservableCollection<WordInfo> TextViews
        {
            get => textViews;
            set
            {
                textViews = value;
                NotifyPropertyChanged(nameof(TextViews));
            }
        }

        public string AppVersion { get; set; }


        public ObservableCollection<SegmentationInfo> SegmentationInfosList
        {
            get; set;
        }

        public ObservableCollection<DatabaseFile> DatabaseFiles { get; set; }

        public DatabaseFile SelectedDatabaseFile
        {
            get => selectedDatabase; set
            {
                selectedDatabase = value;
                NotifyPropertyChanged(nameof(SelectedDatabaseFile));
            }
        }

        public SegmentationInfo SelectedSegmentation
        {
            get => selectedSegmentation; set
            {
                selectedSegmentation = value;
                NotifyPropertyChanged(nameof(SelectedSegmentation));
            }
        }
        public SegmentationOptions SelectedSegmentationOptions { get; set; }

        public bool GuidedResize
        {
            get => guidedResize; set
            {
                guidedResize = value;
                MainWindow.CurrentState.GuidedResize = value;
                NotifyPropertyChanged(nameof(GuidedResize));
            }
        }

        public bool IsStagedSegmentation
        {
            get => isStagedSegmentation; set
            {
                isStagedSegmentation = value;
                NotifyPropertyChanged(nameof(IsStagedSegmentation));
            }
        }

        public XYCutStagedState.XYCutStage CurrentXYCutStage
        {
            get => currentXYCutStage; set
            {
                currentXYCutStage = value;
                NotifyPropertyChanged(nameof(CurrentXYCutStage));
            }
        }



        public MainWindowModel()
        {
            SegmentationInfosList = new ObservableCollection<SegmentationInfo>(new List<SegmentationInfo>
            {
                new SegmentationInfo { Id = 0, Name="ARLSA"},
                new SegmentationInfo { Id = 1, Name="Morphology"},
                new SegmentationInfo { Id = 2, Name="XY-Cut"},
                new SegmentationInfo { Id = 3, Name="Staged XY-Cut"}
            });
            SelectedSegmentation = SegmentationInfosList.Single(x => x.Id == 3);
            SelectedSegmentationOptions = new SegmentationOptions();
            DatabaseFiles = new ObservableCollection<DatabaseFile>();
            AppVersion = App.GetVersion();
        }

        public void UpdateWordInfos(IEnumerable<WordInfo> WordInfos)
        {
            this.WordInfos = new ObservableCollection<WordInfo>(WordInfos);
        }


        private ObservableCollection<WordInfo> wordInfos;
        private ObservableCollection<WordInfo> textViews;
        private SegmentationInfo selectedSegmentation;
        private bool guidedResize;
        private bool isStagedSegmentation;
        private XYCutStagedState.XYCutStage currentXYCutStage;
        private DatabaseFile selectedDatabase;

        //private ObservableCollection<SegmentationInfo> segmentationInfosList;


        public void NotifyPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}
