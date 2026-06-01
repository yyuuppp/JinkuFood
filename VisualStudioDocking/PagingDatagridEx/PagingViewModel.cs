using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Data;
using System.Windows.Input;

namespace VisualStudioDocking.PagingDatagridEx
{
    public class PagingViewModelEx : INotifyPropertyChanged
    {

        public delegate List<object> LoadingDataHandler( );
        public event LoadingDataHandler? loaddatahandler;

        public PagingViewModelEx()
        {
            DataCollection = CollectionViewSource.GetDefaultView(LstEmployeeDetail);

            #region Pagination
            NextCommand = new CommandEx((s) => true, NextPage);
            FirstCommand = new CommandEx((s) => true, FirstPage);
            LastCommand = new CommandEx((s) => true, LastPage);
            PreviousCommand = new CommandEx((s) => true, PreviousPage);
            #endregion
            //LoadData();


        }


        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }


        #region DataCollection
        private ICollectionView _DataCollection;

        public ICollectionView DataCollection
        {
            get { return _DataCollection; }
            set
            {
                _DataCollection = value;
                OnPropertyChanged(nameof(DataCollection));
            }
        }
        #endregion


        #region LstEmployeeDetail
        private ObservableCollection<object> _lstEmployeeDetail = new ObservableCollection<object>();

        public ObservableCollection<object> LstEmployeeDetail
        {
            get { return _lstEmployeeDetail; }
            set
            {
                _lstEmployeeDetail = value;
                OnPropertyChanged(nameof(LstEmployeeDetail));
            }
        }

        #endregion

        public void LoadData()//Read details
        {
            LstOfRecords = loaddatahandler?.Invoke();


            //foreach (var record in ReadCSV(@"D:\WorkingPlace\11_大進\WpfExample\16PagingDatagrid\EmployeeDetails.csv"))
            //{
            //    var data = record.Split(',');
            //    //var empDetails = new T
            //    //{
            //    //    ID = data[0],
            //    //    Name = data[1],
            //    //    Age = data[2],
            //    //    Gender = data[3],
            //    //    Address = data[4]
            //    //};
            //    //LstOfRecords.Add(empDetails);
            //}
            UpdateCollection(LstOfRecords.Take(SelectedRecord));
            UpdateRecordCount();

        }

        private void UpdateCollection(IEnumerable<object> enumerable)
        {
            LstEmployeeDetail.Clear();
            foreach (var item in enumerable)
            {
                LstEmployeeDetail.Add(item);
            }
        }

        IEnumerable<string> ReadCSV(string filePath)
        {
            using (StreamReader reader = new StreamReader(filePath))
            {
                string line = string.Empty;
                while ((line = reader.ReadLine()) != null)
                {
                    var record = line.Trim();
                    if (!string.IsNullOrEmpty(record))
                        yield return record;
                }
            }
        }

        #region Pagination

        public ICommand FirstCommand { get; set; }
        public ICommand PreviousCommand { get; set; }
        public ICommand NextCommand { get; set; }
        public ICommand LastCommand { get; set; }

        private int _currentPage = 1;

        public int CurrentPage
        {
            get { return _currentPage; }
            set
            {
                _currentPage = value;
                OnPropertyChanged(nameof(CurrentPage));
                UpdateEnableState();
            }
        }

        private void UpdateEnableState()
        {
            IsFirstEnabled = CurrentPage > 1;
            IsPreviousEnabled = CurrentPage > 1;
            IsNextEnabled = CurrentPage < NumberOfPages;
            IsLastEnabled = CurrentPage < NumberOfPages;
        }

        private int _selectedRecord = 10;

        public int SelectedRecord
        {
            get { return _selectedRecord; }
            set
            {
                _selectedRecord = value;
                OnPropertyChanged(nameof(CurrentPage));
                UpdateRecordCount();
            }
        }

        private void UpdateRecordCount()
        {
            NumberOfPages = (int)Math.Ceiling((double)LstOfRecords.Count / SelectedRecord);
            NumberOfPages = NumberOfPages == 0 ? 1 : NumberOfPages;
            UpdateCollection(LstOfRecords.Take(SelectedRecord));
            CurrentPage = 1;
        }

        private int _numberOfPages = 10;

        public int NumberOfPages
        {
            get { return _numberOfPages; }
            set
            {
                _numberOfPages = value;
                OnPropertyChanged(nameof(NumberOfPages));
                UpdateEnableState();
            }
        }
        private bool _isFirstEnabled;

        public bool IsFirstEnabled
        {
            get { return _isFirstEnabled; }
            set
            {
                _isFirstEnabled = value;
                OnPropertyChanged(nameof(IsFirstEnabled));
            }
        }
        private bool _isPreviousEnabled;

        public bool IsPreviousEnabled
        {
            get { return _isPreviousEnabled; }
            set
            {
                _isPreviousEnabled = value;
                OnPropertyChanged(nameof(IsPreviousEnabled));
            }
        }
        private bool _isNextEnabled;

        public bool IsNextEnabled
        {
            get { return _isNextEnabled; }
            set
            {
                _isNextEnabled = value;
                OnPropertyChanged(nameof(IsNextEnabled));
            }
        }
        private bool _isLastEnabled;

        public bool IsLastEnabled
        {
            get { return _isLastEnabled; }
            set
            {
                _isLastEnabled = value;
                OnPropertyChanged(nameof(IsLastEnabled));
            }
        }

        public List<object> LstOfRecords { get; private set; } = new List<object>();

        int RecordStartFrom = 0;
        private void PreviousPage(object obj)
        {
            CurrentPage--;
            RecordStartFrom = LstOfRecords.Count - SelectedRecord * (NumberOfPages - (CurrentPage - 1));
            var recorsToShow = LstOfRecords.Skip(RecordStartFrom).Take(SelectedRecord);
            UpdateCollection(recorsToShow);
            UpdateEnableState();
        }

        private void LastPage(object obj)
        {
            var recordsToskip = SelectedRecord * (NumberOfPages - 1);
            UpdateCollection(LstOfRecords.Skip(recordsToskip));
            CurrentPage = NumberOfPages;
            UpdateEnableState();
        }

        private void FirstPage(object obj)
        {
            UpdateCollection(LstOfRecords.Take(SelectedRecord));
            CurrentPage = 1;
            UpdateEnableState();
        }
        private void NextPage(object obj)
        {
            RecordStartFrom = CurrentPage * SelectedRecord;
            var recordsToShow = LstOfRecords.Skip(RecordStartFrom).Take(SelectedRecord);
            UpdateCollection(recordsToShow);
            CurrentPage++;
            UpdateEnableState();
        }

        #endregion
    }
}
