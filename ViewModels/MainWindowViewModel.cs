using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using LiveChartsCore;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using SkiaSharp;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace orelsyslik.ViewModels
{
    public partial class MainWindowViewModel : ViewModelBase
    {
        [ObservableProperty]
        private double alpha = 0.9;

        [ObservableProperty]
        private double beta = 0.023;

        [ObservableProperty]
        private double gamma = 0.3;

        [ObservableProperty]
        private double delta = 0.0012;

        [ObservableProperty]
        private double x0 = 500;

        [ObservableProperty]
        private double y0 = 78;

        [ObservableProperty]
        private double stepH = 0.01;

        [ObservableProperty]
        private double tMax = 100;

        public ObservableCollection<ISeries> TimeSeries { get; } = new();
        public ObservableCollection<ISeries> PhaseSeries { get; } = new();

        public MainWindowViewModel()
        {
            TimeSeries.Add(new LineSeries<double>
            {
                Name = "Суслики (x)",
                Values = new ObservableCollection<double>(),
                Stroke = new SolidColorPaint(SKColors.LimeGreen) { StrokeThickness = 2.5f },
                Fill = null,
                GeometrySize = 0
            });

            TimeSeries.Add(new LineSeries<double>
            {
                Name = "Орлы (y)",
                Values = new ObservableCollection<double>(),
                Stroke = new SolidColorPaint(SKColors.Red) { StrokeThickness = 2.5f },
                Fill = null,
                GeometrySize = 0
            });

            PhaseSeries.Add(new LineSeries<ObservablePoint>
            {
                Name = "Траектория (y от x)",
                Values = new ObservableCollection<ObservablePoint>(),
                Stroke = new SolidColorPaint(SKColors.Cyan) { StrokeThickness = 2f },
                Fill = null,
                GeometrySize = 0
            });
        }

        [RelayCommand]
        private void RunSimulation()
        {
            var xList = new List<double> { X0 };
            var yList = new List<double> { Y0 };
            double x = X0;
            double y = Y0;
            double t = 0;

            while (t < TMax)
            {
                double k1x = Alpha * x - Beta * x * y;
                double k1y = Delta * x * y - Gamma * y;

                double x2 = x + StepH / 2 * k1x;
                double y2 = y + StepH / 2 * k1y;
                double k2x = Alpha * x2 - Beta * x2 * y2;
                double k2y = Delta * x2 * y2 - Gamma * y2;

                double x3 = x + StepH / 2 * k2x;
                double y3 = y + StepH / 2 * k2y;
                double k3x = Alpha * x3 - Beta * x3 * y3;
                double k3y = Delta * x3 * y3 - Gamma * y3;

                double x4 = x + StepH * k3x;
                double y4 = y + StepH * k3y;
                double k4x = Alpha * x4 - Beta * x4 * y4;
                double k4y = Delta * x4 * y4 - Gamma * y4;

                x += (StepH / 6) * (k1x + 2 * k2x + 2 * k3x + k4x);
                y += (StepH / 6) * (k1y + 2 * k2y + 2 * k3y + k4y);

                t += StepH;

                xList.Add(x);
                yList.Add(y);
            }

            var timeX = (ObservableCollection<double>)TimeSeries[0].Values!;
            timeX.Clear();
            foreach (var val in xList) timeX.Add(val);

            var timeY = (ObservableCollection<double>)TimeSeries[1].Values!;
            timeY.Clear();
            foreach (var val in yList) timeY.Add(val);

            var phase = (ObservableCollection<ObservablePoint>)PhaseSeries[0].Values!;
            phase.Clear();
            for (int i = 0; i < xList.Count; i++)
            {
                phase.Add(new ObservablePoint(xList[i], yList[i]));
            }
        }
    }
}