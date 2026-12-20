using System;
using TwoOneTwoGames.UIManager.InfiniteScrollList;
using TwoOneTwoGames.UIManager.Interfaces;
using TwoOneTwoGames.UIManager.Utilities.Extensions;
using TwoOneTwoGames.UIManager.Windows;
using UnityEngine;
using Zenject;

namespace TwoOneTwoGames.UIManager.Components.Interactive.LevelsList
{
    public class LevelsList: MonoBehaviour, IListDataSource
    {
        [SerializeField]
        private InfiniteScrollController _infiniteScrollController;

        [SerializeField]
        private int _columnCount = 1;

        [SerializeField]
        [Tooltip("Lay the levels out from the bottom up: the first level in the bottom row. " +
                 "All the pages load at once, since the rows count from the last level.")]
        private bool _bottomToTop;

        // Injected
        private ILevelsListViewModel _viewModel;
        private IItemViewPool _itemViewPool;
        private IUiHapticsController _uiHapticsController;
        private IUiFunnelPresenter _funnelPresenter;

        // Internal
        private bool _isSetUp;
        private bool _isLoadingAllPages;
        private int _scrollToElementIndex;
        private int _scrollToRow = -1;

        private int RowsCount => Mathf.CeilToInt((float) _viewModel.Levels.Count / _columnCount);

        [Inject]
        private void Initialize(
            IUiFunnelPresenter funnelPresenter,
            ILevelsListViewModel viewModel,
            IItemViewPool itemViewPool,
            IUiHapticsController uiHapticsController)
        {
            _funnelPresenter = funnelPresenter;
            _viewModel = viewModel;
            _uiHapticsController = uiHapticsController;
            _itemViewPool = itemViewPool;
        }

        private void OnEnable()
        {
            _funnelPresenter.FunnelLoadedEvent += OnFunnelLoaded;
            _funnelPresenter.FunnelUnlockedEvent += OnFunnelUnlocked;
            _infiniteScrollController.ListEndEvent += OnListEndEvent;
            _infiniteScrollController.ListViewsReadyEvent += OnListViewsReady;
            if (!_isSetUp)
            {
                // The pool makes a view each time it is given the prefab, so it is given it once.
                _infiniteScrollController.Setup(this, _itemViewPool);
                _isSetUp = true;
            }
            _viewModel.PageLoadedEvent += OnLevelsPageReady;
            LoadLevels();
        }

        private void OnDisable()
        {
            _funnelPresenter.FunnelLoadedEvent -= OnFunnelLoaded;
            _funnelPresenter.FunnelUnlockedEvent -= OnFunnelUnlocked;
            _infiniteScrollController.ListEndEvent -= OnListEndEvent;
            _infiniteScrollController.ListViewsReadyEvent -= OnListViewsReady;
            _viewModel.PageLoadedEvent -= OnLevelsPageReady;

            _infiniteScrollController.Clear();
        }

        private void OnFunnelLoaded(object sender, EventArgs e)
        {
            ResetList();
        }

        private void OnFunnelUnlocked(object sender, int e)
        {
            ResetList();
        }

        private void ResetList()
        {
            _infiniteScrollController.Clear();
            LoadLevels();
        }

        private void LoadLevels()
        {
            _viewModel.Setup();
            if (_bottomToTop)
            {
                LoadAllPages();
            }
            else
            {
                _viewModel.LoadNextPage();
            }
        }

        /// <summary>
        /// Loads every page, then adds all the rows at once, and scrolls the level to show
        /// to the bottom of the view, as the top to bottom list scrolls it to the top.
        /// </summary>
        private void LoadAllPages()
        {
            _isLoadingAllPages = true;
            _scrollToElementIndex = 0;
            int loadedCount;
            do
            {
                loadedCount = _viewModel.Levels.Count;
                _viewModel.LoadNextPage();
            } while (_viewModel.Levels.Count > loadedCount);
            _isLoadingAllPages = false;

            int lastRow = RowsCount - 1;
            _scrollToRow = lastRow - Mathf.Clamp(_scrollToElementIndex - 1, 0, int.MaxValue) / _columnCount;
            _infiniteScrollController.AddPage(RowsCount);
        }

        public void SetItemViewData(IItemView itemView)
        {
            var row = itemView.View.GetComponent<ListRowView>();
            int levelsRow = _bottomToTop ? RowsCount - 1 - itemView.Index : itemView.Index;

            row.SetData(
                _uiHapticsController,
                _viewModel.OnLevelClicked,
                !_funnelPresenter.IsLockedFunnel(),
                _viewModel.Levels.SafeGetRange(levelsRow * _columnCount, _columnCount).ToArray());
        }

        private void OnListEndEvent(object sender, EventArgs e)
        {
            _viewModel.LoadNextPage();
        }

        private void OnListViewsReady(object sender, EventArgs e)
        {
            // Once the rows are in, the list can scroll to one aligned at the bottom.
            if (_scrollToRow < 0 || _infiniteScrollController.GetActiveItemViews().Count == 0)
            {
                return;
            }

            int row = _scrollToRow;
            _scrollToRow = -1;
            _infiniteScrollController.ScrollableList.ToElement(row, AlignAt.Bottom);
            // A jump back to where the list was before a reset is no scroll to the list, so
            // an empty page makes it show the rows in view.
            _infiniteScrollController.AddPage(0);
        }

        private void OnLevelsPageReady(object sender, PageLoadedEventArguments args)
        {
            if (_bottomToTop)
            {
                if (_isLoadingAllPages)
                {
                    _scrollToElementIndex = args.ScrollToElementIndex;
                }
                return;
            }

            _infiniteScrollController.AddPageAndScrollTo(
                Mathf.CeilToInt((float) args.ElementsInPage / _columnCount),
                (Mathf.Clamp(args.ScrollToElementIndex - 1, 0, int.MaxValue)) / _columnCount);
        }
    }
}
