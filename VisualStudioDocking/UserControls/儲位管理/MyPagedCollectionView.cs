using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Telerik.Windows.Data;
using Telerik.Windows.Data;




namespace VisualStudioDocking.UserControls.儲位管理
{
    public class MyPagedCollectionView : IPagedCollectionView, IEnumerable, INotifyPropertyChanged, INotifyCollectionChanged  //   2024.05.09 
    {
        public void SetCount(int count)
        {
            this.count = count;
        }

        #region IPagedCollectionView Members

        public bool CanChangePage
        {
            get { return true; }
        }

        readonly bool isPageChanging = false;
        public bool IsPageChanging
        {
            get { return isPageChanging; }
        }

        int count;
        public int ItemCount
        {
            get { return count; }
        }

        public bool MoveToFirstPage()
        {
            return MoveToPage(0);
        }

        public bool MoveToLastPage()
        {
            var page = PageCount - 1;
            return MoveToPage(page);
        }

        public bool MoveToNextPage()
        {
            var page = pageIndex + 1;
            return MoveToPage(page);
        }

        public bool MoveToPage(int pageIndex)
        {
            if ((pageIndex <= (PageCount - 1)) && pageIndex >= 0)
            {
                this.pageIndex = pageIndex;

                OnPropertyChanged("PageIndex");

                if (CollectionChanged != null)
                {
                    CollectionChanged(this, new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
                }

                return true;
            }

            return false;
        }

        public bool MoveToPreviousPage()
        {
            var page = pageIndex - 1;
            return MoveToPage(page);
        }

        public event EventHandler<EventArgs> PageChanged;

        public event EventHandler<PageChangingEventArgs> PageChanging;  //2024.05.09

        int pageIndex;
        public int PageIndex
        {
            get { return pageIndex; }
        }

        int pageSize;
        public int PageSize
        {
            get
            {
                return pageSize;
            }
            set
            {
                pageSize = value;
            }
        }

        public int TotalItemCount
        {
            get { return count; }
        }

        #endregion


        public int PageCount
        {
            get {
                int a = TotalItemCount;
                int b = PageSize; 

                int div = a / b; //quotient is 1
                int mod = a % b; //remainder is 2

                if (mod == 0)
                    return div;
                else
                    return div + 1; 
            }
        }


        #region IEnumerable Members

        public IEnumerator GetEnumerator()
        {
            TaiJinnEntities db = new TaiJinnEntities(new Model1_Func().BuildConnectionString());
           
            var _dataToWebPage = db.Locs.OrderBy(s=>s.位置).Skip( PageIndex * PageSize).Take(PageSize).ToList();
            return _dataToWebPage.GetEnumerator(); 

            IEnumerator a = (from i in Enumerable.Range(PageIndex * PageSize, PageSize) select i).GetEnumerator(); 
            return (from i in Enumerable.Range(PageIndex * PageSize, PageSize) select i).GetEnumerator();
        }

        #endregion

        #region INotifyPropertyChanged Members

        public event PropertyChangedEventHandler PropertyChanged;

        #endregion

        private void OnPropertyChanged(string propertyName)
        {
            if (PropertyChanged != null)
            {
                PropertyChanged(this, new PropertyChangedEventArgs(propertyName));
            }
        }

        #region INotifyCollectionChanged Members

        public event NotifyCollectionChangedEventHandler CollectionChanged;

        #endregion
    }
}
