using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using BeautyDB.Data.Interfaces;
using BeautyDB.Services;
using OxyPlot;
using OxyPlot.Series;
using OxyPlot.Axes;

namespace BeautyDB.UI;

public partial class StatisticsWindow : Window, INotifyPropertyChanged
{
    private readonly StatisticsService _statisticsService;

    private DateOnly? _startDate;
    private DateOnly? _endDate;
    private PlotModel? _statusPlotModel;
    private PlotModel? _masterPlotModel;
    private PlotModel? _monthPlotModel;

    public DateOnly? StartDate
    {
        get => _startDate;
        set
        {
            _startDate = value;
            OnPropertyChanged();
        }
    }

    public DateOnly? EndDate
    {
        get => _endDate;
        set
        {
            _endDate = value;
            OnPropertyChanged();
        }
    }

    public PlotModel? StatusPlotModel
    {
        get => _statusPlotModel;
        set
        {
            _statusPlotModel = value;
            OnPropertyChanged();
        }
    }

    public PlotModel? MasterPlotModel
    {
        get => _masterPlotModel;
        set
        {
            _masterPlotModel = value;
            OnPropertyChanged();
        }
    }

    public PlotModel? MonthPlotModel
    {
        get => _monthPlotModel;
        set
        {
            _monthPlotModel = value;
            OnPropertyChanged();
        }
    }

    public StatisticsWindow(StatisticsService statisticsService)
    {
        InitializeComponent();
        _statisticsService = statisticsService;
        DataContext = this;
        LoadStatistics();
    }

    private void LoadStatistics()
    {
        var filter = new ReservationsFilter
        {
            StartDate = StartDate,
            EndDate = EndDate
        };

        LoadStatusChart(filter);
        LoadMasterChart(filter);
        LoadMonthChart(filter);
    }

    private void ApplyFilterButton_Click(object sender, RoutedEventArgs e)
    {
        LoadStatistics();
    }

    private void ResetFilterButton_Click(object sender, RoutedEventArgs e)
    {
        StartDate = null;
        EndDate = null;
        LoadStatistics();
    }

    private void LoadStatusChart(ReservationsFilter filter)
    {
        var data = _statisticsService.GetReservationsByStatus(filter);

        var plotModel = new PlotModel { Title = "Распределение по статусам" };

        var pieSeries = new PieSeries
        {
            StrokeThickness = 2.0,
            InsideLabelPosition = 0.5,
            AngleSpan = 360,
            StartAngle = 0
        };

        foreach (var item in data)
        {
            var label = item.Status.ToString();
            pieSeries.Slices.Add(new PieSlice(label, item.Count)
            {
                IsExploded = false 
            });
        }

        plotModel.Series.Add(pieSeries);

        StatusPlotModel = plotModel;
    }

    private void LoadMasterChart(ReservationsFilter filter)
    {
        var data = _statisticsService.GetReservationsByMaster(filter);

        var plotModel = new PlotModel { Title = "Записи по мастерам" };

        var categoryAxis = new CategoryAxis
        {
            Position = AxisPosition.Left, 
            Title = "Мастера"
        };

        foreach (var item in data)
        {
            categoryAxis.Labels.Add(item.MasterName);
        }
        plotModel.Axes.Add(categoryAxis);

        plotModel.Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Bottom, 
            Title = "Количество записей",
            MinimumPadding = 0.1,
            MaximumPadding = 0.1
        });

        var barSeries = new BarSeries
        {
            Title = "Количество записей",
            FillColor = OxyColor.FromRgb(79, 129, 189) 
        };

        foreach (var item in data)
        {
            barSeries.Items.Add(new BarItem { Value = item.Count });
        }
        plotModel.Series.Add(barSeries);

        MasterPlotModel = plotModel;
    }

    private void LoadMonthChart(ReservationsFilter filter)
    {
        var data = _statisticsService.GetReservationsByMonth(filter);

        var plotModel = new PlotModel { Title = "Динамика по месяцам" };

        var categoryAxis = new CategoryAxis
        {
            Position = AxisPosition.Bottom,
            Angle = -15, 
            Title = "Месяцы"
        };

        foreach (var item in data)
        {
            categoryAxis.Labels.Add(item.GetMonthName()); 
        }
        plotModel.Axes.Add(categoryAxis);

        plotModel.Axes.Add(new LinearAxis
        {
            Position = AxisPosition.Left,
            Title = "Количество записей",
            MinimumPadding = 0.1,
            MaximumPadding = 0.1
        });

        var lineSeries = new LineSeries
        {
            Title = "Количество записей",
            Color = OxyColor.FromRgb(79, 129, 189),
            MarkerType = MarkerType.Circle, 
            MarkerSize = 4,
            MarkerFill = OxyColor.FromRgb(79, 129, 189)
        };

        for (int i = 0; i < data.Count; i++)
        {
            lineSeries.Points.Add(new DataPoint(i, data[i].Count));
        }
        plotModel.Series.Add(lineSeries);

        MonthPlotModel = plotModel;
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}