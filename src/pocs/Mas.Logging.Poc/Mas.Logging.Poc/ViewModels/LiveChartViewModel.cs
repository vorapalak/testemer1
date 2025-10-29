using CommunityToolkit.Mvvm.ComponentModel;
using LiveChartsCore;
using LiveChartsCore.Kernel.Sketches;
using LiveChartsCore.SkiaSharpView;
using Mas.Logging.Poc.Model;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
namespace Mas.Logging.Poc.ViewModels
{
    public partial class LiveChartViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<ISeries> _columnSeries = new();

        [ObservableProperty]
        private ObservableCollection<ISeries> _lineSeries = new();

        [ObservableProperty]
        private ObservableCollection<ISeries> _mixedSeries = new();

        [ObservableProperty]
        private ObservableCollection<ICartesianAxis> _xAxis = [new Axis { Labels = new List<string> { } }];

        [ObservableProperty]
        private ObservableCollection<ICartesianAxis> _yAxis = [new Axis { Labels = new List<string> { } }];

        [ObservableProperty]
        private ObservableCollection<ChartData> _series = new();

        [ObservableProperty]
        private ObservableCollection<ChartData> _seriesReverse = new();

        private IEnumerable<int> amounts = [];

        public void UpdateSeries(IEnumerable<ChartData> newSeries)
        {
            _series.Clear();
            _seriesReverse.Clear();
            foreach (var item in newSeries)
            {
                _series.Add(item);
            }

            foreach (var item in newSeries.OrderBy(x=>x.Amount))
            {
                _seriesReverse.Add(item);
            }

            var amountList = newSeries.Select(x => x.Amount).ToList();
            var amountOrderList = newSeries.Select(x => x.Amount).OrderBy(x => x).ToList();
            if(amounts.Count() == amountList.Count && !amounts.Except(amountList).Any())
            {
                return;
            }

            amounts = amountList;
            _columnSeries.Clear();
            _xAxis.Clear();
            _yAxis.Clear();
            _lineSeries.Clear();
            _mixedSeries.Clear();
            _columnSeries.Add(new ColumnSeries<int> { Values = amountList });
            _columnSeries.Add(new ColumnSeries<int> { Values = amountOrderList });
            _lineSeries.Add(new LineSeries<int> { Values = amountList });
            _lineSeries.Add(new LineSeries<int> { Values = amountOrderList });
            _mixedSeries.Add(new ColumnSeries<int> { Values = amountList });
            _mixedSeries.Add(new LineSeries<int> { Values = amountOrderList });
            _mixedSeries.Add(new StepLineSeries<int> { Values = amountList });
            _mixedSeries.Add(new StepLineSeries<int> { Values = amountOrderList });
            _xAxis.Add(new Axis { Labels = newSeries.Select(x => x.Month).ToList() });
            _yAxis.Add(new Axis { Labels = newSeries.Select(x => x.Amount.ToString()).ToList() });
        }
    }
}
