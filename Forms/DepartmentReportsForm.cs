using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using SkillManagementSystem.Services;
using SkillManagementSystem.Services.DTOs;
using SkillManagementSystem.Utilities;

namespace SkillManagementSystem.Forms
{
    public partial class DepartmentReportsForm : Form
    {
        private DataManager dataManager;
        private DepartmentReportsService reportsService;

        private ComboBox cmbDepartment;
        private ComboBox cmbReportType;
        private Button btnGenerate;
        private Button btnExport;
        private Panel resultsPanel;
        private TabControl tabResults;

        //NOT SURE ABOUT POSITION. MAYBE LOCATE INT THE ENUMS FOLDER LATER TO CLEARITY????
        //REPORT TYPES CAN BE EXPANDED, THINK ABOUT ADDING NEW REPORTS LATER!!!!!
        //THINK ABOUT EDDIND EXPORT FUNCTIONALITY LATER TOO!!!!!

        private enum ReportType
        {
            SkillsInventory,
            WorkforceComposition,
            ProcessCapability,
            TrainingNeeds,
            CostAnalysis
        }

        public DepartmentReportsForm(DataManager manager)
        {
            dataManager = manager;
            reportsService = new DepartmentReportsService(dataManager);

            InitializeComponent();
            InitializeCustomComponents();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Department Reports";
            this.Size = new Size(1400, 900);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Top Panel - Controls
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 120,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var titleLabel = new Label
            {
                Text = "Department Reports",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, 10),
                AutoSize = true
            };
            topPanel.Controls.Add(titleLabel);

            int y = 50;

            // Department selector
            var lblDept = new Label
            {
                Text = "Department:",
                Location = new Point(20, y + 3),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            topPanel.Controls.Add(lblDept);

            cmbDepartment = new ComboBox
            {
                Location = new Point(130, y),
                Width = 250,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbDepartment.DisplayMember = "Name";
            cmbDepartment.ValueMember = "Id";
            foreach (var dept in dataManager.Departments)
            {
                cmbDepartment.Items.Add(dept);
            }
            if (cmbDepartment.Items.Count > 0)
                cmbDepartment.SelectedIndex = 0;
            topPanel.Controls.Add(cmbDepartment);

            // Report type selector
            var lblReport = new Label
            {
                Text = "Report Type:",
                Location = new Point(400, y + 3),
                AutoSize = true,
                Font = new Font("Segoe UI", 10)
            };
            topPanel.Controls.Add(lblReport);

            cmbReportType = new ComboBox
            {
                Location = new Point(500, y),
                Width = 300,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Font = new Font("Segoe UI", 10)
            };
            cmbReportType.Items.Add("Skills Inventory");
            cmbReportType.Items.Add("Workforce Composition");
            cmbReportType.Items.Add("Process Capability");
            cmbReportType.Items.Add("Training Needs Analysis");
            cmbReportType.Items.Add("Cost Analysis");
            cmbReportType.SelectedIndex = 0;
            topPanel.Controls.Add(cmbReportType);

            // Generate button
            btnGenerate = new Button
            {
                Text = "Generate Report",
                Location = new Point(820, y - 5),
                Width = 150,
                Height = 35,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnGenerate.Click += BtnGenerate_Click;
            topPanel.Controls.Add(btnGenerate);

         

            this.Controls.Add(topPanel);

            // Results Panel
            resultsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.FromArgb(240, 240, 240),
                AutoScroll = true,
                Padding = new Padding(20)
            };

            // Welcome message
            var welcomeLabel = new Label
            {
                Text = "Select a department and report type, then click 'Generate Report'",
                Font = new Font("Segoe UI", 12),
                ForeColor = Color.Gray,
                AutoSize = true,
                Location = new Point(40, 40)
            };
            resultsPanel.Controls.Add(welcomeLabel);

            this.Controls.Add(resultsPanel);
        }

        private void BtnGenerate_Click(object sender, EventArgs e)
        {
            if (cmbDepartment.SelectedItem == null)
            {
                MessageBox.Show("Please select a department.", "Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                btnGenerate.Enabled = false;
                btnGenerate.Text = "Generating...";
                Application.DoEvents();

                var department = (Models.Department)cmbDepartment.SelectedItem;
                var reportType = (ReportType)cmbReportType.SelectedIndex;

                switch (reportType)
                {
                    case ReportType.SkillsInventory:
                        DisplaySkillsInventoryReport(department.Id);
                        break;
                    case ReportType.WorkforceComposition:
                        DisplayWorkforceCompositionReport(department.Id);
                        break;
                    case ReportType.ProcessCapability:
                        DisplayProcessCapabilityReport(department.Id);
                        break;
                    case ReportType.TrainingNeeds:
                        DisplayTrainingNeedsReport(department.Id);
                        break;
                    case ReportType.CostAnalysis:
                        DisplayCostAnalysisReport(department.Id);
                        break;
                }

                
                btnGenerate.Enabled = true;
                btnGenerate.Text = "Generate Report";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error generating report: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnGenerate.Enabled = true;
                btnGenerate.Text = "Generate Report";
            }
        }

        private void DisplaySkillsInventoryReport(int departmentId)
        {
            var report = reportsService.GenerateSkillsInventoryReport(departmentId);

            resultsPanel.Controls.Clear();

            // Tab control for different views
            tabResults = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10)
            };

            // Tab 1: Summary
            var tabSummary = new TabPage("Summary");
            var summaryPanel = CreateSkillsInventorySummary(report);
            tabSummary.Controls.Add(summaryPanel);
            tabResults.TabPages.Add(tabSummary);

            // Tab 2: Detailed Grid
            var tabDetails = new TabPage("Detailed Skills");
            var gridPanel = CreateSkillsInventoryGrid(report);
            tabDetails.Controls.Add(gridPanel);
            tabResults.TabPages.Add(tabDetails);

            // Tab 3: Charts
            var tabCharts = new TabPage("Visualizations");
            var chartsPanel = CreateSkillsInventoryCharts(report);
            tabCharts.Controls.Add(chartsPanel);
            tabResults.TabPages.Add(tabCharts);

            resultsPanel.Controls.Add(tabResults);
        }

        private Panel CreateSkillsInventorySummary(DepartmentSkillsInventoryReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            int y = 20;

            // Title
            var title = new Label
            {
                Text = $"Skills Inventory - {report.Department.Name}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, y),
                AutoSize = true
            };
            panel.Controls.Add(title);
            y += 50;

            // Metric Cards
            var metricsFlow = new FlowLayoutPanel
            {
                Location = new Point(20, y),
                Width = 1300,
                Height = 150,
                FlowDirection = FlowDirection.LeftToRight
            };

            metricsFlow.Controls.Add(CreateSummaryCard("Total Employees",
                report.TotalEmployees.ToString(), Color.FromArgb(33, 150, 243))); // Blue
            metricsFlow.Controls.Add(CreateSummaryCard("Total Skills",
                report.TotalSkills.ToString(), Color.FromArgb(76, 175, 80)));  // Green
            metricsFlow.Controls.Add(CreateSummaryCard("Avg. Proficiency",
                report.AverageProficiencyLevel.ToString("F2"), Color.FromArgb(255, 152, 0))); // Orange
            metricsFlow.Controls.Add(CreateSummaryCard("Critical Skills",
                report.Skills.Count(s => s.Status == "Critical").ToString(), Color.FromArgb(244, 67, 54))); // Red

            panel.Controls.Add(metricsFlow);
            y += 170;

            // Top Skills Summary
            var lblTop = new Label
            {
                Text = "Top 10 Skills by Employee Count:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, y),
                AutoSize = true
            };
            panel.Controls.Add(lblTop);
            y += 40;

            var topSkills = report.Skills
                .OrderByDescending(s => s.TotalEmployeesWithSkill)
                .Take(10)
                .ToList();

            var gridTop = new DataGridView
            {
                Location = new Point(20, y),
                Width = 1300,
                Height = 300,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            gridTop.DataSource = topSkills.Select(s => new
            {
                Skill = s.SkillName,
                Total = s.TotalEmployeesWithSkill,
                Developing = s.DevelopingCount,
                Competent = s.CompetentCount,
                Advanced = s.AdvancedCount,
                Expert = s.ExpertCount,
                DeptAvg = s.DepartmentAverageProficiency.ToString("F2"),
                Status = s.Status
            }).ToList();

            // Color code by status
            gridTop.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == gridTop.Columns["Status"].Index && e.Value != null)
                {
                    var status = e.Value.ToString();
                    e.CellStyle.BackColor = status switch
                    {
                        "Critical" => Color.FromArgb(255, 200, 200), // Light Red
                        "Weak" => Color.FromArgb(255, 235, 200), // Light Orange
                        "Adequate" => Color.FromArgb(255, 255, 200), // Light Yellow
                        "Strong" => Color.FromArgb(200, 255, 200), // Light Green
                        _ => Color.White
                    };
                }
            };

            panel.Controls.Add(gridTop);

            return panel;
        }

        private Panel CreateSkillsInventoryGrid(DepartmentSkillsInventoryReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            grid.DataSource = report.Skills.Select(s => new
            {
                Skill = s.SkillName,
                Status = s.Status,
                Critical = s.IsCriticalSkill ? "Yes" : "No",
                Total = s.TotalEmployeesWithSkill,
                Developing = s.DevelopingCount,
                Competent = s.CompetentCount,
                Advanced = s.AdvancedCount,
                Expert = s.ExpertCount,
                DeptAvg = s.DepartmentAverageProficiency.ToString("F2"),
                CompanyAvg = s.CompanyAverageProficiency.ToString("F2")
            }).ToList();

            // Color coding
            grid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == grid.Columns["Status"].Index && e.Value != null)
                {
                    var status = e.Value.ToString();
                    e.CellStyle.BackColor = status switch
                    {
                        "Critical" => Color.FromArgb(255, 200, 200),
                        "Weak" => Color.FromArgb(255, 235, 200),
                        "Adequate" => Color.FromArgb(255, 255, 200),
                        "Strong" => Color.FromArgb(200, 255, 200),
                        _ => Color.White
                    };
                }
            };

            panel.Controls.Add(grid);

            return panel;
        }

        private Panel CreateSkillsInventoryCharts(DepartmentSkillsInventoryReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            // Chart 1: Top Skills Distribution
            var chart1 = new Chart
            {
                Location = new Point(20, 20),
                Width = 650,
                Height = 350,
                BackColor = Color.White
            };

            var chartArea1 = new ChartArea();
            chartArea1.AxisX.LabelStyle.Angle = -45;
            chartArea1.AxisY.Title = "Number of Employees";
            chart1.ChartAreas.Add(chartArea1);

            var topSkills = report.Skills.OrderByDescending(s => s.TotalEmployeesWithSkill).Take(10).ToList();

            var series1 = new Series("Employees")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(33, 150, 243)
            };

            foreach (var skill in topSkills)
            {
                series1.Points.AddXY(skill.SkillName, skill.TotalEmployeesWithSkill);
            }

            chart1.Series.Add(series1);
            chart1.Titles.Add(new Title("Top 10 Skills by Employee Count")
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            });

            panel.Controls.Add(chart1);

            // Chart 2: Proficiency Distribution
            var chart2 = new Chart
            {
                Location = new Point(690, 20),
                Width = 650,
                Height = 350,
                BackColor = Color.White
            };

            var chartArea2 = new ChartArea();
            chart2.ChartAreas.Add(chartArea2);

            var totalDeveloping = report.Skills.Sum(s => s.DevelopingCount);
            var totalCompetent = report.Skills.Sum(s => s.CompetentCount);
            var totalAdvanced = report.Skills.Sum(s => s.AdvancedCount);
            var totalExpert = report.Skills.Sum(s => s.ExpertCount);

            var series2 = new Series("Proficiency")
            {
                ChartType = SeriesChartType.Pie
            };

            series2.Points.AddXY("Developing", totalDeveloping);
            series2.Points.AddXY("Competent", totalCompetent);
            series2.Points.AddXY("Advanced", totalAdvanced);
            series2.Points.AddXY("Expert", totalExpert);

            series2.Points[0].Color = Color.FromArgb(255, 152, 0);
            series2.Points[1].Color = Color.FromArgb(255, 193, 7);
            series2.Points[2].Color = Color.FromArgb(76, 175, 80);
            series2.Points[3].Color = Color.FromArgb(33, 150, 243);

            foreach (var point in series2.Points)
            {
                point.Label = $"{point.AxisLabel}\n{point.YValues[0]}";
            }

            chart2.Series.Add(series2);
            chart2.Titles.Add(new Title("Overall Proficiency Distribution")
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            });

            var legend2 = new Legend();
            legend2.Docking = Docking.Bottom;
            chart2.Legends.Add(legend2);

            panel.Controls.Add(chart2);

            // Chart 3: Status Distribution
            var chart3 = new Chart
            {
                Location = new Point(20, 390),
                Width = 650,
                Height = 350,
                BackColor = Color.White
            };

            var chartArea3 = new ChartArea();
            chart3.ChartAreas.Add(chartArea3);

            var series3 = new Series("Status")
            {
                ChartType = SeriesChartType.Pie
            };

            var statusGroups = report.Skills.GroupBy(s => s.Status).ToList();
            // Set colors for each status point
            for (int i = 0; i < series3.Points.Count; i++)
            {
                var point = series3.Points[i];
                switch (point.AxisLabel)
                {
                    case "Critical":
                        point.Color = Color.FromArgb(255, 204, 204);
                        break;
                    case "Weak":
                        point.Color = Color.FromArgb(255, 235, 204);
                        break;
                    case "Adequate":
                        point.Color = Color.FromArgb(255, 255, 204);
                        break;
                    case "Strong":
                        point.Color = Color.FromArgb(204, 255, 204);
                        break;
                }
            }

            foreach (var point in series3.Points)
            {
                point.Label = $"{point.AxisLabel}\n{point.YValues[0]}";
            }

            chart3.Series.Add(series3);
            chart3.Titles.Add(new Title("Skills Status Distribution")
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            });

            panel.Controls.Add(chart3);

            return panel;
        }

        private Panel CreateSummaryCard(string title, string value, Color color)
        {
            var card = new Panel
            {
                Width = 300,
                Height = 120,
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(10)
            };

            var lblTitle = new Label
            {
                Text = title,
                Location = new Point(15, 15),
                AutoSize = true,
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.Gray
            };
            card.Controls.Add(lblTitle);

            var lblValue = new Label
            {
                Text = value,
                Location = new Point(15, 45),
                AutoSize = true,
                Font = new Font("Segoe UI", 24, FontStyle.Bold),
                ForeColor = color
            };
            card.Controls.Add(lblValue);

            return card;
        }
                
        private void DisplayWorkforceCompositionReport(int departmentId)
        {
            var report = reportsService.GenerateWorkforceCompositionReport(departmentId);

            resultsPanel.Controls.Clear();

            tabResults = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10)
            };

            // Tab 1: Summary
            var tabSummary = new TabPage("Summary");
            var summaryPanel = CreateWorkforceCompositionSummary(report);
            tabSummary.Controls.Add(summaryPanel);
            tabResults.TabPages.Add(tabSummary);

            // Tab 2: Position Levels
            var tabLevels = new TabPage("Position Levels");
            var levelsGrid = CreateWorkforceLevelsGrid(report);
            tabLevels.Controls.Add(levelsGrid);
            tabResults.TabPages.Add(tabLevels);

            // Tab 3: Charts
            var tabCharts = new TabPage("Visualizations");
            var chartsPanel = CreateWorkforceCompositionCharts(report);
            tabCharts.Controls.Add(chartsPanel);
            tabResults.TabPages.Add(tabCharts);

            resultsPanel.Controls.Add(tabResults);
        }

        private Panel CreateWorkforceCompositionSummary(DepartmentWorkforceCompositionReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            int y = 20;

            var title = new Label
            {
                Text = $"Workforce Composition - {report.Department.Name}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, y),
                AutoSize = true
            };
            panel.Controls.Add(title);
            y += 50;

            // Metric Cards
            var metricsFlow = new FlowLayoutPanel
            {
                Location = new Point(20, y),
                Width = 1300,
                Height = 150,
                FlowDirection = FlowDirection.LeftToRight
            };

            metricsFlow.Controls.Add(CreateSummaryCard("Active Employees",
                report.ActiveEmployees.ToString(), Color.FromArgb(76, 175, 80)));
            metricsFlow.Controls.Add(CreateSummaryCard("Avg. Salary",
                report.AverageSalary.ToString("C0"), Color.FromArgb(33, 150, 243)));
            metricsFlow.Controls.Add(CreateSummaryCard("Avg. Tenure",
                $"{report.AverageTenureYears:F1} years", Color.FromArgb(255, 152, 0)));
            metricsFlow.Controls.Add(CreateSummaryCard("Diversity Index",
                $"{report.SkillsDiversityIndex:F0}/100", Color.FromArgb(156, 39, 176)));

            panel.Controls.Add(metricsFlow);

            return panel;
        }

        private Panel CreateWorkforceLevelsGrid(DepartmentWorkforceCompositionReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            grid.DataSource = report.PositionLevels.Select(pl => new
            {
                Level = pl.Level,
                Name = pl.LevelName,
                Employees = pl.EmployeeCount,
                Capacity = pl.Capacity,
                Utilization = pl.Capacity > 0 ? $"{(double)pl.EmployeeCount / pl.Capacity * 100:F1}%" : "N/A",
                AvgSalary = pl.AverageSalary.ToString("C0"),
                Positions = string.Join(", ", pl.PositionNames)
            }).ToList();

            panel.Controls.Add(grid);
            return panel;
        }

        private Panel CreateWorkforceCompositionCharts(DepartmentWorkforceCompositionReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            // Chart 1: Tenure Distribution
            var chart1 = new Chart
            {
                Location = new Point(20, 20),
                Width = 650,
                Height = 350,
                BackColor = Color.White
            };

            var chartArea1 = new ChartArea();
            chart1.ChartAreas.Add(chartArea1);

            var series1 = new Series("Tenure")
            {
                ChartType = SeriesChartType.Pie
            };

            foreach (var bucket in report.TenureDistribution.Where(t => t.EmployeeCount > 0))
            {
                var point = series1.Points.AddXY(bucket.Range, bucket.EmployeeCount);
                series1.Points[point].Label = $"{bucket.Range}\n{bucket.EmployeeCount} ({bucket.Percentage:F0}%)";
            }

            chart1.Series.Add(series1);
            chart1.Titles.Add(new Title("Tenure Distribution")
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            });

            var legend1 = new Legend();
            legend1.Docking = Docking.Bottom;
            chart1.Legends.Add(legend1);

            panel.Controls.Add(chart1);

            // Chart 2: Salary Distribution
            var chart2 = new Chart
            {
                Location = new Point(690, 20),
                Width = 650,
                Height = 350,
                BackColor = Color.White
            };

            var chartArea2 = new ChartArea();
            chart2.ChartAreas.Add(chartArea2);

            var series2 = new Series("Salary")
            {
                ChartType = SeriesChartType.Column,
                Color = Color.FromArgb(76, 175, 80)
            };

            foreach (var bucket in report.SalaryDistribution)
            {
                series2.Points.AddXY(bucket.Range, bucket.EmployeeCount);
            }

            chart2.Series.Add(series2);
            chart2.Titles.Add(new Title("Salary Distribution")
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            });
            chartArea2.AxisX.LabelStyle.Angle = -45;
            chartArea2.AxisY.Title = "Number of Employees";

            panel.Controls.Add(chart2);

            return panel;
        }

        private void DisplayProcessCapabilityReport(int departmentId)
        {
            var report = reportsService.GenerateProcessCapabilityReport(departmentId);

            resultsPanel.Controls.Clear();

            tabResults = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10)
            };

            // Tab 1: Summary
            var tabSummary = new TabPage("Summary");
            var summaryPanel = CreateProcessCapabilitySummary(report);
            tabSummary.Controls.Add(summaryPanel);
            tabResults.TabPages.Add(tabSummary);

            // Tab 2: Process Details
            var tabDetails = new TabPage("Process Details");
            var detailsGrid = CreateProcessCapabilityGrid(report);
            tabDetails.Controls.Add(detailsGrid);
            tabResults.TabPages.Add(tabDetails);

            // Tab 3: Charts
            var tabCharts = new TabPage("Visualizations");
            var chartsPanel = CreateProcessCapabilityCharts(report);
            tabCharts.Controls.Add(chartsPanel);
            tabResults.TabPages.Add(tabCharts);

            resultsPanel.Controls.Add(tabResults);
        }

        private Panel CreateProcessCapabilitySummary(DepartmentProcessCapabilityReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            int y = 20;

            var title = new Label
            {
                Text = $"Process Capability - {report.Department.Name}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, y),
                AutoSize = true
            };
            panel.Controls.Add(title);
            y += 50;

            // Metric Cards
            var metricsFlow = new FlowLayoutPanel
            {
                Location = new Point(20, y),
                Width = 1300,
                Height = 150,
                FlowDirection = FlowDirection.LeftToRight
            };

            metricsFlow.Controls.Add(CreateSummaryCard("Total Processes",
                report.TotalProcesses.ToString(), Color.FromArgb(33, 150, 243)));
            metricsFlow.Controls.Add(CreateSummaryCard("Fully Covered",
                report.FullyCoveredProcesses.ToString(), Color.FromArgb(76, 175, 80)));
            metricsFlow.Controls.Add(CreateSummaryCard("Partially Covered",
                report.PartiallyCoveredProcesses.ToString(), Color.FromArgb(255, 193, 7)));
            metricsFlow.Controls.Add(CreateSummaryCard("No Coverage",
                report.NoCoverageProcesses.ToString(), Color.FromArgb(244, 67, 54)));

            panel.Controls.Add(metricsFlow);
            y += 170;

            // Critical processes list
            var lblCritical = new Label
            {
                Text = "Critical & High Risk Processes:",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(20, y),
                AutoSize = true
            };
            panel.Controls.Add(lblCritical);
            y += 40;

            var criticalProcesses = report.Processes
                .Where(p => p.RiskLevel == "Critical" || p.RiskLevel == "High")
                .ToList();

            var gridCritical = new DataGridView
            {
                Location = new Point(20, y),
                Width = 1300,
                Height = 300,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            gridCritical.DataSource = criticalProcesses.Select(p => new
            {
                Process = p.Process.Name,
                RiskLevel = p.RiskLevel,
                Current = p.CurrentCapableWorkers,
                Target = p.TargetWorkers,
                Gap = p.WorkerGap,
                Status = p.CoverageStatus,
                MissingSkills = p.MissingSkills.Count
            }).ToList();

            // Color code by risk
            gridCritical.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == gridCritical.Columns["RiskLevel"].Index && e.Value != null)
                {
                    var risk = e.Value.ToString();
                    e.CellStyle.BackColor = risk switch
                    {
                        "Critical" => Color.FromArgb(255, 200, 200),
                        "High" => Color.FromArgb(255, 235, 200),
                        "Medium" => Color.FromArgb(255, 255, 200),
                        _ => Color.White
                    };
                }
            };

            panel.Controls.Add(gridCritical);

            return panel;
        }

        private Panel CreateProcessCapabilityGrid(DepartmentProcessCapabilityReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            grid.DataSource = report.Processes.Select(p => new
            {
                Process = p.Process.Name,
                RiskLevel = p.RiskLevel,
                Coverage = p.CoverageStatus,
                Current = p.CurrentCapableWorkers,
                Target = p.TargetWorkers,
                Gap = p.WorkerGap,
                Positions = string.Join(", ", p.AssignedPositionNames),
                CapableEmployees = string.Join(", ", p.CapableEmployeeNames),
                MissingSkills = p.MissingSkills.Count
            }).ToList();

            grid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == grid.Columns["RiskLevel"].Index && e.Value != null)
                {
                    var risk = e.Value.ToString();
                    e.CellStyle.BackColor = risk switch
                    {
                        "Critical" => Color.FromArgb(255, 200, 200),
                        "High" => Color.FromArgb(255, 235, 200),
                        "Medium" => Color.FromArgb(255, 255, 200),
                        _ => Color.FromArgb(200, 255, 200)
                    };
                }
            };

            panel.Controls.Add(grid);
            return panel;
        }

        private Panel CreateProcessCapabilityCharts(DepartmentProcessCapabilityReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            // Chart 1: Coverage Status
            var chart1 = new Chart
            {
                Location = new Point(20, 20),
                Width = 650,
                Height = 350,
                BackColor = Color.White
            };

            var chartArea1 = new ChartArea();
            chart1.ChartAreas.Add(chartArea1);

            var series1 = new Series("Coverage")
            {
                ChartType = SeriesChartType.Pie
            };

            series1.Points.AddXY("Fully Covered", report.FullyCoveredProcesses);
            series1.Points.AddXY("Partially Covered", report.PartiallyCoveredProcesses);
            series1.Points.AddXY("No Coverage", report.NoCoverageProcesses);

            series1.Points[0].Color = Color.FromArgb(76, 175, 80);
            series1.Points[1].Color = Color.FromArgb(255, 193, 7);
            series1.Points[2].Color = Color.FromArgb(244, 67, 54);

            foreach (var point in series1.Points)
            {
                point.Label = $"{point.AxisLabel}\n{point.YValues[0]}";
            }

            chart1.Series.Add(series1);
            chart1.Titles.Add(new Title("Process Coverage Status")
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            });

            panel.Controls.Add(chart1);

            // Chart 2: Risk Distribution
            var chart2 = new Chart
            {
                Location = new Point(690, 20),
                Width = 650,
                Height = 350,
                BackColor = Color.White
            };

            var chartArea2 = new ChartArea();
            chart2.ChartAreas.Add(chartArea2);

            var series2 = new Series("Risk")
            {
                ChartType = SeriesChartType.Column
            };

            var riskCounts = report.Processes.GroupBy(p => p.RiskLevel).ToDictionary(g => g.Key, g => g.Count());

            series2.Points.AddXY("Critical", riskCounts.GetValueOrDefault("Critical", 0));
            series2.Points.AddXY("High", riskCounts.GetValueOrDefault("High", 0));
            series2.Points.AddXY("Medium", riskCounts.GetValueOrDefault("Medium", 0));
            series2.Points.AddXY("Low", riskCounts.GetValueOrDefault("Low", 0));

            series2.Points[0].Color = Color.FromArgb(244, 67, 54);
            series2.Points[1].Color = Color.FromArgb(255, 152, 0);
            series2.Points[2].Color = Color.FromArgb(255, 193, 7);
            series2.Points[3].Color = Color.FromArgb(76, 175, 80);

            chart2.Series.Add(series2);
            chart2.Titles.Add(new Title("Risk Level Distribution")
            {
                Font = new Font("Segoe UI", 12, FontStyle.Bold)
            });
            chartArea2.AxisY.Title = "Number of Processes";

            panel.Controls.Add(chart2);

            return panel;
        }

        private void DisplayTrainingNeedsReport(int departmentId)
        {
            var report = reportsService.GenerateTrainingNeedsReport(departmentId);

            resultsPanel.Controls.Clear();

            tabResults = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10)
            };

            // Tab 1: Summary
            var tabSummary = new TabPage("Summary");
            var summaryPanel = CreateTrainingNeedsSummary(report);
            tabSummary.Controls.Add(summaryPanel);
            tabResults.TabPages.Add(tabSummary);

            // Tab 2: Skill Gaps
            var tabGaps = new TabPage("Skill Gaps");
            var gapsGrid = CreateTrainingGapsGrid(report);
            tabGaps.Controls.Add(gapsGrid);
            tabResults.TabPages.Add(tabGaps);

            // Tab 3: Recommended Trainings
            var tabTrainings = new TabPage("Recommended Trainings");
            var trainingsGrid = CreateRecommendedTrainingsGrid(report);
            tabTrainings.Controls.Add(trainingsGrid);
            tabResults.TabPages.Add(tabTrainings);

            resultsPanel.Controls.Add(tabResults);
        }

        private Panel CreateTrainingNeedsSummary(DepartmentTrainingNeedsReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            int y = 20;

            var title = new Label
            {
                Text = $"Training Needs Analysis - {report.Department.Name}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, y),
                AutoSize = true
            };
            panel.Controls.Add(title);
            y += 50;

            // Metric Cards
            var metricsFlow = new FlowLayoutPanel
            {
                Location = new Point(20, y),
                Width = 1300,
                Height = 150,
                FlowDirection = FlowDirection.LeftToRight
            };

            metricsFlow.Controls.Add(CreateSummaryCard("Total Gaps",
                report.TotalSkillGaps.ToString(), Color.FromArgb(33, 150, 243)));
            metricsFlow.Controls.Add(CreateSummaryCard("Critical",
                report.CriticalGaps.ToString(), Color.FromArgb(244, 67, 54)));
            metricsFlow.Controls.Add(CreateSummaryCard("Est. Cost",
                report.EstimatedTotalTrainingCost.ToString("C0"), Color.FromArgb(255, 152, 0)));
            metricsFlow.Controls.Add(CreateSummaryCard("Est. Hours",
                report.EstimatedTotalTrainingHours.ToString(), Color.FromArgb(76, 175, 80)));

            panel.Controls.Add(metricsFlow);

            return panel;
        }

        private Panel CreateTrainingGapsGrid(DepartmentTrainingNeedsReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            grid.DataSource = report.TrainingNeeds.Select(tn => new
            {
                Skill = tn.SkillName,
                Priority = tn.Priority,
                EmployeesNeeding = tn.EmployeesNeedingTraining,
                ProcessesImpacted = tn.ProcessesImpacted,
                PositionsRequiring = tn.PositionsRequiring,
                EstCost = tn.EstimatedCost.ToString("C0"),
                Reason = tn.Reason
            }).ToList();

            grid.CellFormatting += (s, e) =>
            {
                if (e.ColumnIndex == grid.Columns["Priority"].Index && e.Value != null)
                {
                    var priority = e.Value.ToString();
                    e.CellStyle.BackColor = priority switch
                    {
                        "Critical" => Color.FromArgb(255, 200, 200),
                        "High" => Color.FromArgb(255, 235, 200),
                        "Medium" => Color.FromArgb(255, 255, 200),
                        _ => Color.White
                    };
                }
            };

            panel.Controls.Add(grid);
            return panel;
        }

        private Panel CreateRecommendedTrainingsGrid(DepartmentTrainingNeedsReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            grid.DataSource = report.RecommendedTrainings.Select(rt => new
            {
                Training = rt.Training.Name,
                Priority = rt.Priority,
                Eligible = rt.EligibleEmployees,
                GapsClosed = rt.GapsClosed,
                ProcessesEnabled = rt.ProcessesEnabled,
                ROI = rt.ROI.ToString("F2"),
                Cost = rt.Training.Cost.ToString("C0"),
                Hours = rt.Training.DurationHours,
                Skills = string.Join(", ", rt.SkillsAddressed)
            }).ToList();

            panel.Controls.Add(grid);
            return panel;
        }

        private void DisplayCostAnalysisReport(int departmentId)
        {
            var report = reportsService.GenerateCostAnalysisReport(departmentId);

            resultsPanel.Controls.Clear();

            tabResults = new TabControl
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 10)
            };

            // Tab 1: Summary
            var tabSummary = new TabPage("Summary");
            var summaryPanel = CreateCostAnalysisSummary(report);
            tabSummary.Controls.Add(summaryPanel);
            tabResults.TabPages.Add(tabSummary);

            // Tab 2: Training Costs
            var tabTraining = new TabPage("Training Costs");
            var trainingGrid = CreateTrainingCostsGrid(report);
            tabTraining.Controls.Add(trainingGrid);
            tabResults.TabPages.Add(tabTraining);

            // Tab 3: Process Costs
            var tabProcess = new TabPage("Process Costs");
            var processGrid = CreateProcessCostsGrid(report);
            tabProcess.Controls.Add(processGrid);
            tabResults.TabPages.Add(tabProcess);

            resultsPanel.Controls.Add(tabResults);
        }

        private Panel CreateCostAnalysisSummary(DepartmentCostAnalysisReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            int y = 20;

            var title = new Label
            {
                Text = $"Cost Analysis - {report.Department.Name}",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(20, y),
                AutoSize = true
            };
            panel.Controls.Add(title);
            y += 50;

            // Metric Cards
            var metricsFlow = new FlowLayoutPanel
            {
                Location = new Point(20, y),
                Width = 1300,
                Height = 150,
                FlowDirection = FlowDirection.LeftToRight
            };

            metricsFlow.Controls.Add(CreateSummaryCard("Total Payroll",
                report.TotalPayroll.ToString("C0"), Color.FromArgb(33, 150, 243)));
            metricsFlow.Controls.Add(CreateSummaryCard("Training Investment",
                report.TotalTrainingInvestment.ToString("C0"), Color.FromArgb(76, 175, 80)));
            metricsFlow.Controls.Add(CreateSummaryCard("Hiring Costs",
                report.TotalHiringCosts.ToString("C0"), Color.FromArgb(255, 152, 0)));
            metricsFlow.Controls.Add(CreateSummaryCard("Projected Annual",
                report.ProjectedAnnualCost.ToString("C0"), Color.FromArgb(156, 39, 176)));

            panel.Controls.Add(metricsFlow);

            return panel;
        }

        private Panel CreateTrainingCostsGrid(DepartmentCostAnalysisReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            grid.DataSource = report.TrainingCosts.Select(tc => new
            {
                Training = tc.TrainingName,
                Completed = tc.EmployeesCompleted,
                TotalCost = tc.TotalCost.ToString("C0"),
                TotalHours = tc.TotalHours,
                CostPerEmployee = tc.EmployeesCompleted > 0 ? (tc.TotalCost / tc.EmployeesCompleted).ToString("C0") : "$0",
                Skills = string.Join(", ", tc.SkillsGained)
            }).ToList();

            panel.Controls.Add(grid);
            return panel;
        }

        private Panel CreateProcessCostsGrid(DepartmentCostAnalysisReport report)
        {
            var panel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                Padding = new Padding(20)
            };

            var grid = new DataGridView
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                BackgroundColor = Color.White
            };

            grid.DataSource = report.ProcessCosts.Select(pc => new
            {
                Process = pc.ProcessName,
                CapableWorkers = pc.CapableWorkers,
                MaintenanceCost = pc.CostToMaintainCapability.ToString("C0")
            }).ToList();

            panel.Controls.Add(grid);
            return panel;
        }

        

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1400, 900);
            this.Name = "DepartmentReportsForm";
            this.ResumeLayout(false);
        }
    }
}