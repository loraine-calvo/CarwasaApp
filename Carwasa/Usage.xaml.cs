using Carwasa.Services;
using Microsoft.Maui.Controls;

namespace Carwasa
{
    public partial class Usage : ContentPage
    {
        private string _activeTab = "Usage";
        private const string ActiveColor = "#00AEEF";
        private const string InactiveColor = "#888888";
        private const double FlyoutWidth = 270;

        private int _currentMonth = 6;
        private int _currentYear = 2026;

        private readonly Dictionary<(int, int), MonthData> _monthData = new()
        {
            { (1, 2026), new MonthData {
                TotalConsumption = 14.2, DailyAverage = 458, EstCost = 333.70,
                DeltaPercent = -5.1, IsOnTrack = true, PrevConsumption = 14.9,
                RatePerCubic = 23.50, ServiceFee = 100.00, IsPaid = true,
                BarValues = new[] { 420, 470, 560, 430, 410 },
                BarLabels = new[] { "Jan 1", "Jan 7", "Jan 14", "Jan 21", "Jan 28" },
                PeakIndex = 2
            }},
            { (2, 2026), new MonthData {
                TotalConsumption = 13.8, DailyAverage = 493, EstCost = 324.30,
                DeltaPercent = -2.8, IsOnTrack = true, PrevConsumption = 14.2,
                RatePerCubic = 23.50, ServiceFee = 100.00, IsPaid = true,
                BarValues = new[] { 400, 450, 530, 410, 390 },
                BarLabels = new[] { "Feb 1", "Feb 7", "Feb 14", "Feb 21", "Feb 28" },
                PeakIndex = 2
            }},
            { (3, 2026), new MonthData {
                TotalConsumption = 15.0, DailyAverage = 484, EstCost = 352.50,
                DeltaPercent = 8.7, IsOnTrack = false, PrevConsumption = 13.8,
                RatePerCubic = 23.50, ServiceFee = 100.00, IsPaid = true,
                BarValues = new[] { 440, 500, 610, 470, 450 },
                BarLabels = new[] { "Mar 1", "Mar 7", "Mar 14", "Mar 21", "Mar 28" },
                PeakIndex = 2
            }},
            { (4, 2026), new MonthData {
                TotalConsumption = 15.6, DailyAverage = 520, EstCost = 366.60,
                DeltaPercent = 4.0, IsOnTrack = false, PrevConsumption = 15.0,
                RatePerCubic = 23.50, ServiceFee = 100.00, IsPaid = true,
                BarValues = new[] { 460, 510, 640, 490, 470 },
                BarLabels = new[] { "Apr 1", "Apr 7", "Apr 14", "Apr 21", "Apr 28" },
                PeakIndex = 2
            }},
            { (5, 2026), new MonthData {
                TotalConsumption = 17.9, DailyAverage = 578, EstCost = 420.65,
                DeltaPercent = 14.7, IsOnTrack = false, PrevConsumption = 15.6,
                RatePerCubic = 23.50, ServiceFee = 100.00, IsPaid = false,
                BarValues = new[] { 520, 590, 650, 610, 580 },
                BarLabels = new[] { "May 1", "May 8", "May 15", "May 22", "May 29" },
                PeakIndex = 2
            }},
            { (6, 2026), new MonthData {
                TotalConsumption = 16.4, DailyAverage = 547, EstCost = 385.20,
                DeltaPercent = -8.5, IsOnTrack = true, PrevConsumption = 17.9,
                RatePerCubic = 23.50, ServiceFee = 100.00, IsPaid = false,
                BarValues = new[] { 480, 620, 780, 540, 520 },
                BarLabels = new[] { "Jun 1", "Jun 7", "Jun 14", "Jun 21", "Jun 28" },
                PeakIndex = 2
            }},
            { (7, 2026), new MonthData {
                TotalConsumption = 18.1, DailyAverage = 584, EstCost = 425.35,
                DeltaPercent = 10.4, IsOnTrack = false, PrevConsumption = 16.4,
                RatePerCubic = 23.50, ServiceFee = 100.00, IsPaid = false,
                BarValues = new[] { 530, 640, 800, 570, 550 },
                BarLabels = new[] { "Jul 1", "Jul 7", "Jul 14", "Jul 21", "Jul 28" },
                PeakIndex = 2
            }}
        };

        public Usage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            _activeTab = "Usage";
            UpdateTabBar();
            BindUI();
        }

        // ── HAMBURGER / FLYOUT ───────────────────────────────
        private async void OnMenuTapped(object sender, TappedEventArgs e)
        {
            FlyoutUserNameLabel.Text = SessionService.CurrentUser?.FullName ?? "Guest";
            FlyoutOverlay.IsVisible = true;
            await FlyoutPanel.TranslateTo(0, 0, 260, Easing.CubicOut);
        }

        private async void OnOverlayTapped(object sender, TappedEventArgs e)
            => await CloseFlyout();

        private async Task CloseFlyout()
        {
            await FlyoutPanel.TranslateTo(FlyoutWidth, 0, 220, Easing.CubicIn);
            FlyoutOverlay.IsVisible = false;
        }

        private async void OnViewProfileTapped(object sender, EventArgs e)
        {
            await CloseFlyout();
            await Shell.Current.GoToAsync(nameof(ProfilePage));
        }

        private async void OnFlyoutSettingsTapped(object sender, TappedEventArgs e)
        {
            await CloseFlyout();
            await Shell.Current.GoToAsync("///SettingsPage");
        }

        private void OnLogoutTapped(object sender, TappedEventArgs e)
            => LogoutDialog.IsVisible = true;

        private void OnLogoutCancelTapped(object sender, EventArgs e)
            => LogoutDialog.IsVisible = false;

        private async void OnLogoutContinueTapped(object sender, EventArgs e)
        {
            LogoutDialog.IsVisible = false;
            await CloseFlyout();
            await Shell.Current.GoToAsync("///SignInPage");
        }

        // ── MONTH NAVIGATION ─────────────────────────────────
        private void OnPrevMonthTapped(object? sender, TappedEventArgs e)
        {
            _currentMonth--;
            if (_currentMonth < 1) { _currentMonth = 12; _currentYear--; }
            BindUI();
        }

        private void OnNextMonthTapped(object? sender, TappedEventArgs e)
        {
            _currentMonth++;
            if (_currentMonth > 12) { _currentMonth = 1; _currentYear++; }
            BindUI();
        }

        private async void OnMonthDropdownTapped(object? sender, TappedEventArgs e)
        {
            string[] months = {
                "January","February","March","April","May","June",
                "July","August","September","October","November","December"
            };
            string? result = await DisplayActionSheet(
                $"Select Month ({_currentYear})", "Cancel", null, months);
            if (!string.IsNullOrEmpty(result) && result != "Cancel")
            {
                _currentMonth = Array.IndexOf(months, result) + 1;
                BindUI();
            }
        }

        // ── BIND UI ──────────────────────────────────────────
        private void BindUI()
        {
            MonthLabel.Text = $"{GetMonthName(_currentMonth)} {_currentYear}  ▾";

            var key = (_currentMonth, _currentYear);
            if (!_monthData.TryGetValue(key, out var data))
            {
                ConsumptionLabel.Text = "0.0";
                DailyAverageLabel.Text = "— L/day";
                EstCostLabel.Text = "₱0.00";
                TipLabel.Text = "No data available for this month.";
                return;
            }

            ConsumptionLabel.Text = $"{data.TotalConsumption:F1}";
            DailyAverageLabel.Text = $"{data.DailyAverage} L/day";
            EstCostLabel.Text = $"₱{data.EstCost:F2}";

            bool down = data.DeltaPercent < 0;
            DeltaBadgeLabel.Text = down ? $"↓ {Math.Abs(data.DeltaPercent):F1}%" : $"↑ {data.DeltaPercent:F1}%";
            DeltaBadgeLabel.TextColor = down ? Color.FromArgb("#2E7D32") : Color.FromArgb("#C62828");
            DeltaBadgeFrame.BackgroundColor = down ? Color.FromArgb("#E8F5E9") : Color.FromArgb("#FFEBEE");

            if (data.IsPaid)
            {
                OnTrackLabel.Text = "✓ Paid";
                OnTrackLabel.TextColor = Color.FromArgb("#FFFFFF");
                OnTrackFrame.BackgroundColor = Color.FromArgb("#2E7D32");
                OnTrackFrame.BorderColor = Color.FromArgb("#2E7D32");
            }
            else if (data.IsOnTrack)
            {
                OnTrackLabel.Text = "✓ On Track";
                OnTrackLabel.TextColor = Color.FromArgb("#2E7D32");
                OnTrackFrame.BackgroundColor = Color.FromArgb("#E8F5E9");
                OnTrackFrame.BorderColor = Color.FromArgb("#4CAF50");
            }
            else
            {
                OnTrackLabel.Text = "✗ Off Track";
                OnTrackLabel.TextColor = Color.FromArgb("#C62828");
                OnTrackFrame.BackgroundColor = Color.FromArgb("#FFEBEE");
                OnTrackFrame.BorderColor = Color.FromArgb("#EF9A9A");
            }

            TipLabel.Text = data.IsPaid
                ? "✅ This bill has already been paid. Thank you for paying on time!"
                : down
                    ? $"Tip: Your usage is {Math.Abs(data.DeltaPercent):F1}% lower than last month. Great job! You're conserving water."
                    : $"Tip: Your usage is {data.DeltaPercent:F1}% higher than last month. Try to reduce daily consumption.";

            CurrentMonthNameLabel.Text = $"{GetMonthName(_currentMonth)} {_currentYear}";
            CurrentMonthValueLabel.Text = $"{data.TotalConsumption:F1} m³";
            PrevMonthNameLabel.Text = GetPrevMonthLabel();
            PrevMonthValueLabel.Text = $"{data.PrevConsumption:F1} m³";

            double maxVal = Math.Max(data.TotalConsumption, data.PrevConsumption);
            UpdateBar(CurrentMonthBar, data.TotalConsumption / maxVal);
            UpdateBar(PrevMonthBar, data.PrevConsumption / maxVal);

            double diff = data.PrevConsumption - data.TotalConsumption;
            double diffPct = Math.Abs(diff / data.PrevConsumption * 100.0);
            bool saved = diff > 0;

            DiffArrow.Text = saved ? "↓" : "↑";
            DiffArrow.TextColor = saved ? Color.FromArgb("#2E7D32") : Color.FromArgb("#C62828");
            DiffBadgeLabel.Text = $"{Math.Abs(diff):F1} m³";
            DiffPctLabel.Text = saved ? $"({diffPct:F1}% less)" : $"({diffPct:F1}% more)";
            DiffPctLabel.TextColor = saved ? Color.FromArgb("#2E7D32") : Color.FromArgb("#C62828");
            DiffBadgeFrame.BackgroundColor = saved ? Color.FromArgb("#E8F5E9") : Color.FromArgb("#FFEBEE");

            double total = (data.TotalConsumption * data.RatePerCubic) + data.ServiceFee;
            RateLabel.Text = $"₱{data.RatePerCubic:F2}";
            ServiceFeeLabel.Text = $"₱{data.ServiceFee:F2}";
            TotalAmountLabel.Text = data.IsPaid ? "✓ PAID" : $"₱{total:F2}";
            TotalAmountLabel.FontSize = data.IsPaid ? 14 : 16;

            RefreshChart(data);
        }

        // ── CHART ────────────────────────────────────────────
        private void RefreshChart(MonthData d)
        {
            int peak = d.BarValues.Max();
            double maxHeight = 122.0;

            var bars = new[] { Bar1, Bar2, Bar3, Bar4, Bar5 };
            var vals = new[] { BarVal1, BarVal2, BarVal3, BarVal4, BarVal5 };
            var xlbls = new[] { XLabel1, XLabel2, XLabel3, XLabel4, XLabel5 };

            for (int i = 0; i < 5; i++)
            {
                bool isPeak = i == d.PeakIndex;
                double ratio = (double)d.BarValues[i] / peak;
                bars[i].HeightRequest = Math.Max(12, ratio * maxHeight);
                bars[i].BackgroundColor = Color.FromArgb("#00AEEF");
                bars[i].Opacity = isPeak ? 1.0 : 0.4;
                vals[i].Text = $"{d.BarValues[i]} L";
                vals[i].TextColor = isPeak ? Color.FromArgb("#00AEEF") : Color.FromArgb("#555555");
                xlbls[i].Text = d.BarLabels[i];
            }

            PeakTooltipLabel.Text = $"Peak Usage\n{d.BarLabels[d.PeakIndex]} - {d.BarValues[d.PeakIndex]} L";
            AvgLabel.Text = $"Avg: {d.DailyAverage} L\n{d.BarValues.Min()} L";
        }

        // ── TAB BAR ──────────────────────────────────────────
        private async void OnTabTapped(object sender, TappedEventArgs e)
        {
            if (e.Parameter is not string tab) return;
            switch (tab)
            {
                case "Home": await Shell.Current.GoToAsync("///MainPage"); break;
                case "Usage": _activeTab = "Usage"; UpdateTabBar(); break;
                case "History": await Shell.Current.GoToAsync("///HistoryPage"); break;
                case "Services": await Shell.Current.GoToAsync("///ServicesPage"); break;
            }
        }

        private void UpdateTabBar()
        {
            LabelHome.TextColor = Color.FromArgb(InactiveColor);
            LabelUsage.TextColor = Color.FromArgb(InactiveColor);
            LabelHistory.TextColor = Color.FromArgb(InactiveColor);
            LabelServices.TextColor = Color.FromArgb(InactiveColor);

            LabelHome.FontAttributes = FontAttributes.None;
            LabelUsage.FontAttributes = FontAttributes.None;
            LabelHistory.FontAttributes = FontAttributes.None;
            LabelServices.FontAttributes = FontAttributes.None;

            switch (_activeTab)
            {
                case "Home":
                    LabelHome.TextColor = Color.FromArgb(ActiveColor);
                    LabelHome.FontAttributes = FontAttributes.Bold; break;
                case "Usage":
                    LabelUsage.TextColor = Color.FromArgb(ActiveColor);
                    LabelUsage.FontAttributes = FontAttributes.Bold; break;
                case "History":
                    LabelHistory.TextColor = Color.FromArgb(ActiveColor);
                    LabelHistory.FontAttributes = FontAttributes.Bold; break;
                case "Services":
                    LabelServices.TextColor = Color.FromArgb(ActiveColor);
                    LabelServices.FontAttributes = FontAttributes.Bold; break;
            }
        }

        // ── EVENT HANDLERS ───────────────────────────────────
        private async void OnBackTapped(object? sender, TappedEventArgs e)
            => await Shell.Current.GoToAsync("///MainPage");

        private async void OnViewDetailsTapped(object? sender, TappedEventArgs e)
            => await DisplayAlert("Billing Details", "Billing details page coming soon.", "OK");

        // ── HELPERS ──────────────────────────────────────────
        private static string GetMonthName(int m)
            => new DateTime(2000, m, 1).ToString("MMMM");

        private string GetPrevMonthLabel()
        {
            int pm = _currentMonth - 1, py = _currentYear;
            if (pm < 1) { pm = 12; py--; }
            return $"{GetMonthName(pm)} {py}";
        }

        private static void UpdateBar(Grid barGrid, double ratio)
        {
            if (barGrid.ColumnDefinitions.Count < 2) return;
            double filled = Math.Clamp(ratio * 100.0, 1.0, 100.0);
            double unfilled = 100.0 - filled;
            barGrid.ColumnDefinitions[0].Width = new GridLength(filled, GridUnitType.Star);
            barGrid.ColumnDefinitions[1].Width = new GridLength(unfilled, GridUnitType.Star);
        }
    }

    public class MonthData
    {
        public double TotalConsumption { get; set; }
        public int DailyAverage { get; set; }
        public double EstCost { get; set; }
        public double DeltaPercent { get; set; }
        public bool IsOnTrack { get; set; }
        public bool IsPaid { get; set; }
        public double PrevConsumption { get; set; }
        public double RatePerCubic { get; set; }
        public double ServiceFee { get; set; }
        public int[] BarValues { get; set; } = Array.Empty<int>();
        public string[] BarLabels { get; set; } = Array.Empty<string>();
        public int PeakIndex { get; set; }
    }
}