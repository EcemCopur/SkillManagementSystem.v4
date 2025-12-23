using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using SkillManagementSystem.Services;
using SkillManagementSystem.Utilities;

namespace SkillManagementSystem.Forms
{
    public partial class DashboardForm : Form
    {
        private DataManager dataManager;
        private DashboardService dashboardService;

        private Panel metricsPanel;
        private Panel chartsPanel;
        private Button btnRefresh;

        public DashboardForm(DataManager manager)
        {
            dataManager = manager;
            dashboardService = new DashboardService(dataManager);

            InitializeComponent();
            InitializeCustomComponents();
            LoadDashboard();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Executive Dashboard";
            this.Size = new Size(1400, 900);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Title and Refresh Button
            var titlePanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 60,
                BackColor = Color.FromArgb(0, 120, 215),
                Padding = new Padding(20, 10, 20, 10)
            };

            var titleLabel = new Label
            {
                Text = "Executive Dashboard",
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = Color.White,
                AutoSize = true,
                Location = new Point(20, 15)
            };
            titlePanel.Controls.Add(titleLabel);

            btnRefresh = new Button
            {
                Text = "🔄 Refresh",
                Location = new Point(1250, 15),
                Width = 100,
                Height = 35,
                BackColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnRefresh.Click += (s, e) => LoadDashboard();
            titlePanel.Controls.Add(btnRefresh);

            this.Controls.Add(titlePanel);

            // Main container with scroll
            var mainContainer = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.FromArgb(240, 240, 240)
            };

            // Metrics Panel (Top Cards)
            metricsPanel = new Panel
            {
                Location = new Point(20, 20),
                Width = 1340,
                Height = 160,
                BackColor = Color.Transparent
            };
            mainContainer.Controls.Add(metricsPanel);

            // Charts Panel (2x2 Grid)
            chartsPanel = new Panel
            {
                Location = new Point(20, 200),
                Width = 1340,
                Height = 600,
                BackColor = Color.Transparent
            };
            mainContainer.Controls.Add(chartsPanel);

            this.Controls.Add(mainContainer);
        }

        private void LoadDashboard()
        {
            try
            {
                btnRefresh.Enabled = false;
                btnRefresh.Text = "Loading...";
                Application.DoEvents();

                var dashboard = dashboardService.GenerateDashboard();

                DisplayMetricsCards(dashboard);
                DisplayCharts(dashboard);

                btnRefresh.Enabled = true;
                btnRefresh.Text = "🔄 Refresh";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading dashboard: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnRefresh.Enabled = true;
                btnRefresh.Text = "🔄 Refresh";
            }
        }

        private void DisplayMetricsCards(Services.DTOs.DashboardData dashboard)
        {
            metricsPanel.Controls.Clear();

            // Card 1: Workforce Health
            var card1 = CreateMetricCard(
                "Workforce Health",
                dashboard.WorkforceHealth.HealthStatus,
                $"{dashboard.WorkforceHealth.TotalEmployees} employees\n" +
                $"Capacity: {dashboard.WorkforceHealth.CapacityUtilization:F1}%\n" +
                $"Skills Coverage: {dashboard.WorkforceHealth.SkillsCoveragePercentage:F1}%",
                GetHealthColor(dashboard.WorkforceHealth.HealthStatus),
                0
            );
            metricsPanel.Controls.Add(card1);

            // Card 2: Training Investment
            var card2 = CreateMetricCard(
                "Training Investment",
                $"{dashboard.TrainingInvestment.TotalBudgetSpent:C0}",
                $"{dashboard.TrainingInvestment.EmployeesInTraining} in training\n" +
                $"{dashboard.TrainingInvestment.TrainingsCompleted} completed\n" +
                $"{dashboard.TrainingInvestment.AverageHoursPerEmployee:F1} hrs/employee",
                Color.FromArgb(76, 175, 80),
                335
            );
            metricsPanel.Controls.Add(card2);

            // Card 3: Risk Indicators
            var card3 = CreateMetricCard(
                "Risk Indicators",
                dashboard.RiskIndicators.OverallRiskLevel,
                $"SPF Processes: {dashboard.RiskIndicators.SinglePointOfFailureProcesses}\n" +
                $"Positions w/ 0 candidates: {dashboard.RiskIndicators.PositionsWithZeroCandidates}\n" +
                $"High priority gaps: {dashboard.RiskIndicators.HighPrioritySkillGaps}",
                GetRiskColor(dashboard.RiskIndicators.OverallRiskLevel),
                670
            );
            metricsPanel.Controls.Add(card3);

            // Card 4: Recruitment Status
            var card4 = CreateMetricCard(
                "Recruitment Status",
                $"{dashboard.RecruitmentStatus.OpenPositions} Open",
                $"Avg. days to fill: {dashboard.RecruitmentStatus.AverageDaysToFill:F0}\n" +
                $"Internal hires: {dashboard.RecruitmentStatus.InternalHirePercentage:F0}%\n" +
                $"Recent hires: {dashboard.RecruitmentStatus.InternalHires + dashboard.RecruitmentStatus.ExternalHires}",
                Color.FromArgb(33, 150, 243),
                1005
            );
            metricsPanel.Controls.Add(card4);
        }

        private Panel CreateMetricCard(string title, string mainValue, string details, Color accentColor, int x)
        {
            var card = new Panel
            {
                Location = new Point(x, 0),
                Width = 325,
                Height = 150,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            // Accent bar
            var accent = new Panel
            {
                Location = new Point(0, 0),
                Width = 5,
                Height = 150,
                BackColor = accentColor
            };
            card.Controls.Add(accent);

            // Title
            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(15, 10),
                AutoSize = true,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(100, 100, 100)
            };
            card.Controls.Add(lblTitle);

            // Main value
            var lblValue = new Label
            {
                Text = mainValue,
                Location = new Point(15, 35),
                AutoSize = true,
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = accentColor
            };
            card.Controls.Add(lblValue);

            // Details
            var lblDetails = new Label
            {
                Text = details,
                Location = new Point(15, 80),
                Width = 300,
                Height = 60,
                Font = new Font("Segoe UI", 9),
                ForeColor = Color.FromArgb(100, 100, 100)
            };
            card.Controls.Add(lblDetails);

            return card;
        }

        private void DisplayCharts(Services.DTOs.DashboardData dashboard)
        {
            chartsPanel.Controls.Clear();

            // Chart 1: Skills Distribution (Top Left)
            var chart1 = CreateSkillsDistributionChart(dashboard);
            chart1.Location = new Point(0, 0);
            chartsPanel.Controls.Add(chart1);

            // Chart 2: Department Capabilities (Top Right)
            var chart2 = CreateDepartmentCapabilitiesChart(dashboard);
            chart2.Location = new Point(670, 0);
            chartsPanel.Controls.Add(chart2);

            // Chart 3: Training Pipeline (Bottom Left)
            var chart3 = CreateTrainingPipelineChart(dashboard);
            chart3.Location = new Point(0, 300);
            chartsPanel.Controls.Add(chart3);

            // Chart 4: Vacancy Trends (Bottom Right)
            var chart4 = CreateVacancyTrendsChart(dashboard);
            chart4.Location = new Point(670, 300);
            chartsPanel.Controls.Add(chart4);
        }

        private Chart CreateSkillsDistributionChart(Services.DTOs.DashboardData dashboard)
        {
            var chart = new Chart
            {
                Width = 660,
                Height = 290,
                BackColor = Color.White
            };

            var chartArea = new ChartArea();
            chartArea.AxisX.LabelStyle.Angle = -45;
            chartArea.AxisX.Interval = 1;
            chartArea.AxisX.Title = "Skills";
            chartArea.AxisY.Title = "Number of Employees";
            chart.ChartAreas.Add(chartArea);

            // Add series for each skill level
            var seriesDeveloping = new Series("Developing") { ChartType = SeriesChartType.StackedColumn };
            var seriesCompetent = new Series("Competent") { ChartType = SeriesChartType.StackedColumn };
            var seriesAdvanced = new Series("Advanced") { ChartType = SeriesChartType.StackedColumn };
            var seriesExpert = new Series("Expert") { ChartType = SeriesChartType.StackedColumn };

            foreach (var skill in dashboard.SkillsDistribution.Take(10))
            {
                seriesDeveloping.Points.AddXY(skill.SkillName, skill.DevelopingCount);
                seriesCompetent.Points.AddXY(skill.SkillName, skill.CompetentCount);
                seriesAdvanced.Points.AddXY(skill.SkillName, skill.AdvancedCount);
                seriesExpert.Points.AddXY(skill.SkillName, skill.ExpertCount);
            }

            seriesDeveloping.Color = Color.FromArgb(255, 152, 0);
            seriesCompetent.Color = Color.FromArgb(255, 193, 7);
            seriesAdvanced.Color = Color.FromArgb(76, 175, 80);
            seriesExpert.Color = Color.FromArgb(33, 150, 243);

            chart.Series.Add(seriesDeveloping);
            chart.Series.Add(seriesCompetent);
            chart.Series.Add(seriesAdvanced);
            chart.Series.Add(seriesExpert);

            // Add title
            var title = new Title("Skills Distribution - Top 10 Skills");
            title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            chart.Titles.Add(title);

            // Add legend
            var legend = new Legend();
            legend.Docking = Docking.Bottom;
            chart.Legends.Add(legend);

            return chart;
        }

        private Chart CreateDepartmentCapabilitiesChart(Services.DTOs.DashboardData dashboard)
        {
            var chart = new Chart
            {
                Width = 660,
                Height = 290,
                BackColor = Color.White
            };

            var chartArea = new ChartArea();
            chartArea.AxisX.LabelStyle.Angle = -45;
            chartArea.AxisX.Interval = 1;
            chartArea.AxisY.Title = "Percentage";
            chartArea.AxisY.Maximum = 100;
            chart.ChartAreas.Add(chartArea);

            var seriesFull = new Series("Fully Covered") { ChartType = SeriesChartType.StackedColumn100 };
            var seriesPartial = new Series("Partially Covered") { ChartType = SeriesChartType.StackedColumn100 };
            var seriesNone = new Series("No Coverage") { ChartType = SeriesChartType.StackedColumn100 };

            foreach (var dept in dashboard.DepartmentCapabilities)
            {
                seriesFull.Points.AddXY(dept.DepartmentName, dept.FullyCoveredPercentage);
                seriesPartial.Points.AddXY(dept.DepartmentName, dept.PartiallyCoveredPercentage);
                seriesNone.Points.AddXY(dept.DepartmentName, dept.NoCoveragePercentage);
            }

            seriesFull.Color = Color.FromArgb(76, 175, 80);
            seriesPartial.Color = Color.FromArgb(255, 193, 7);
            seriesNone.Color = Color.FromArgb(244, 67, 54);

            chart.Series.Add(seriesFull);
            chart.Series.Add(seriesPartial);
            chart.Series.Add(seriesNone);

            var title = new Title("Department Process Coverage");
            title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            chart.Titles.Add(title);

            var legend = new Legend();
            legend.Docking = Docking.Bottom;
            chart.Legends.Add(legend);

            return chart;
        }

        private Chart CreateTrainingPipelineChart(Services.DTOs.DashboardData dashboard)
        {
            var chart = new Chart
            {
                Width = 660,
                Height = 290,
                BackColor = Color.White
            };

            var chartArea = new ChartArea();
            chartArea.AxisX.LabelStyle.Angle = -45;
            chartArea.AxisX.Interval = 1;
            chartArea.AxisY.Title = "Enrolled Employees";
            chart.ChartAreas.Add(chartArea);

            var series = new Series("Enrolled")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(33, 150, 243)
            };

            foreach (var training in dashboard.TrainingPipeline.Take(8))
            {
                var point = series.Points.AddXY(training.TrainingName, training.EnrolledEmployees);
                series.Points[point].ToolTip =
                    $"{training.TrainingName}\n" +
                    $"Date: {training.ScheduledDate:MMM dd, yyyy}\n" +
                    $"Enrolled: {training.EnrolledEmployees}\n" +
                    $"Skills: {string.Join(", ", training.SkillsToImprove)}";
            }

            chart.Series.Add(series);

            var title = new Title("Training Pipeline - Upcoming");
            title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            chart.Titles.Add(title);

            return chart;
        }

        private Chart CreateVacancyTrendsChart(Services.DTOs.DashboardData dashboard)
        {
            var chart = new Chart
            {
                Width = 660,
                Height = 290,
                BackColor = Color.White
            };

            var chartArea = new ChartArea();
            chartArea.AxisX.Title = "Month";
            chartArea.AxisY.Title = "Open Positions";
            chart.ChartAreas.Add(chartArea);

            // Group by department
            var departments = dashboard.VacancyTrends.Select(v => v.DepartmentName).Distinct().ToList();
            var colors = new[]
            {
                Color.FromArgb(33, 150, 243),
                Color.FromArgb(76, 175, 80),
                Color.FromArgb(255, 152, 0),
                Color.FromArgb(156, 39, 176),
                Color.FromArgb(244, 67, 54)
            };

            int colorIndex = 0;
            foreach (var dept in departments)
            {
                var series = new Series(dept)
                {
                    ChartType = SeriesChartType.Line,
                    BorderWidth = 3,
                    Color = colors[colorIndex % colors.Length]
                };

                var deptData = dashboard.VacancyTrends
                    .Where(v => v.DepartmentName == dept)
                    .OrderBy(v => v.Date)
                    .ToList();

                foreach (var data in deptData)
                {
                    series.Points.AddXY(data.Date.ToString("MMM"), data.OpenPositions);
                }

                chart.Series.Add(series);
                colorIndex++;
            }

            var title = new Title("Vacancy Trends - Last 6 Months");
            title.Font = new Font("Segoe UI", 12, FontStyle.Bold);
            chart.Titles.Add(title);

            var legend = new Legend();
            legend.Docking = Docking.Right;
            chart.Legends.Add(legend);

            return chart;
        }

        private Color GetHealthColor(string status)
        {
            return status switch
            {
                "Excellent" => Color.FromArgb(76, 175, 80),
                "Good" => Color.FromArgb(139, 195, 74),
                "Fair" => Color.FromArgb(255, 193, 7),
                "Poor" => Color.FromArgb(244, 67, 54),
                _ => Color.Gray
            };
        }

        private Color GetRiskColor(string riskLevel)
        {
            return riskLevel switch
            {
                "Low" => Color.FromArgb(76, 175, 80),
                "Medium" => Color.FromArgb(255, 193, 7),
                "High" => Color.FromArgb(255, 152, 0),
                "Critical" => Color.FromArgb(244, 67, 54),
                _ => Color.Gray
            };
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1400, 900);
            this.Name = "DashboardForm";
            this.ResumeLayout(false);
        }
    }
}