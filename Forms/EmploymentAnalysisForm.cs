using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using SkillManagementSystem.Models;
using SkillManagementSystem.Services;
using SkillManagementSystem.Services.DTOs;
using SkillManagementSystem.Utilities;

namespace SkillManagementSystem.Forms
{
    public partial class EmploymentAnalysisForm : Form
    {
        private DataManager dataManager;
        private EmploymentAnalysisService analysisService;

        private ComboBox cmbDepartmentFilter, cmbLevelFilter, cmbPosition;
        private NumericUpDown numTrainingCost;
        private Button btnAnalyze, btnRefresh;
        private DataGridView gridCandidates;
        private Panel resultsPanel;
        private FlowLayoutPanel flowLayout;
        private Label lblExternalCost, lblPositionInfo;

        public EmploymentAnalysisForm(DataManager manager)
        {
            dataManager = manager;
            analysisService = new EmploymentAnalysisService(dataManager);

            InitializeComponent();
            InitializeCustomComponents();
            LoadOpenPositions();
        }

        private void InitializeCustomComponents()
        {
            this.Text = "Employment Analysis";
            this.Size = new Size(1400, 800);
            this.StartPosition = FormStartPosition.CenterScreen;

            // Top Panel - Filters and Controls
            var topPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 150,
                BackColor = Color.White,
                Padding = new Padding(10)
            };

            var titleLabel = new Label
            {
                Text = "Employment Analysis - Open Positions",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };
            topPanel.Controls.Add(titleLabel);

            int y = 50;

            // Department Filter
            AddLabel(topPanel, "Filter by Department:", 10, y);
            cmbDepartmentFilter = new ComboBox
            {
                Location = new Point(159, y),
                Width = 200,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDepartmentFilter.Items.Add("All Departments");
            foreach (var dept in dataManager.Departments)
            {
                cmbDepartmentFilter.Items.Add(dept.Name);
            }
            cmbDepartmentFilter.SelectedIndex = 0;
            cmbDepartmentFilter.SelectedIndexChanged += (s, e) => LoadOpenPositions();
            topPanel.Controls.Add(cmbDepartmentFilter);

            // Level Filter
            AddLabel(topPanel, "Position Level:", 370, y);
            cmbLevelFilter = new ComboBox
            {
                Location = new Point(480, y),
                Width = 150,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbLevelFilter.Items.AddRange(new object[] { "All Levels", "1-2", "3-4", "5+" });
            cmbLevelFilter.SelectedIndex = 0;
            cmbLevelFilter.SelectedIndexChanged += (s, e) => LoadOpenPositions();
            topPanel.Controls.Add(cmbLevelFilter);

            y += 40;

            // Position Selection
            AddLabel(topPanel, "Select Position:", 10, y);
            cmbPosition = new ComboBox
            {
                Location = new Point(150, y),
                Width = 400,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbPosition.DisplayMember = "DisplayText";
            cmbPosition.ValueMember = "Position";
            cmbPosition.SelectedIndexChanged += (s, e) => UpdateRequiredSkillsCount();
            topPanel.Controls.Add(cmbPosition);

            // Required Skills Count Label
            var lblReqSkills = new Label
            {
                Name = "lblRequiredSkills",
                Text = "Required Skills: 0",
                Location = new Point(560, y + 3),
                AutoSize = true,
                Font = new Font("Segoe UI", 9, FontStyle.Italic),
                ForeColor = Color.Gray
            };
            topPanel.Controls.Add(lblReqSkills);

            // Training Cost Parameter
            AddLabel(topPanel, "Training Cost/Level:", 720, y);
            numTrainingCost = new NumericUpDown
            {
                Location = new Point(859, y),
                Width = 100,
                Minimum = 0,
                Maximum = 100000,
                Value = 5000,
                Increment = 500,
                DecimalPlaces = 0
            };
            topPanel.Controls.Add(numTrainingCost);

            // Analyze Button
            btnAnalyze = new Button
            {
                Text = "Analyze Position",
                Location = new Point(970, y - 5),
                Width = 150,
                Height = 35,
                BackColor = Color.FromArgb(0, 120, 215),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 10, FontStyle.Bold)
            };
            btnAnalyze.Click += BtnAnalyze_Click;
            topPanel.Controls.Add(btnAnalyze);

            btnRefresh = new Button
            {
                Text = "Refresh",
                Location = new Point(1130, y - 5),
                Width = 80,
                Height = 35,
                BackColor = Color.FromArgb(100, 180, 100),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9, FontStyle.Bold)
            };
            btnRefresh.Click += (s, e) => LoadOpenPositions();
            topPanel.Controls.Add(btnRefresh);

            this.Controls.Add(topPanel);

            
            resultsPanel = new Panel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.WhiteSmoke,
                AutoScroll = true,
                Padding = new Padding(10, 170, 10, 10) 
            };

            
            flowLayout = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                FlowDirection = FlowDirection.TopDown,
                WrapContents = false,
                AutoScroll = true,
                Padding = new Padding(10), 
                BackColor = Color.WhiteSmoke
            };
            resultsPanel.Controls.Add(flowLayout);

            this.Controls.Add(resultsPanel);

            // Add resize handler
            this.Resize += EmploymentAnalysisForm_Resize;

            ShowWelcomeMessage();
        }

        private void AddLabel(Control parent, string text, int x, int y)
        {
            var label = new Label
            {
                Text = text,
                Location = new Point(x, y + 3),
                AutoSize = true,
                Font = new Font("Segoe UI", 9)
            };
            parent.Controls.Add(label);
        }

        private void UpdateRequiredSkillsCount()
        {
            if (cmbPosition.SelectedItem == null) return;

            try
            {
                var selectedItem = (dynamic)cmbPosition.SelectedItem;
                Position position = selectedItem.Position;

                var requiredSkillsCount = dataManager.PositionRequiredSkills.Count(prs => prs.PositionId == position.Id);

                var lblReqSkills = this.Controls.Find("lblRequiredSkills", true).FirstOrDefault() as Label;
                if (lblReqSkills != null)
                {
                    lblReqSkills.Text = $"Required Skills: {requiredSkillsCount}";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating required skills: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadOpenPositions()
        {
            cmbPosition.Items.Clear();

            var openPositions = analysisService.GetOpenPositions();

            // Apply filters
            if (cmbDepartmentFilter.SelectedIndex > 0)
            {
                var deptName = cmbDepartmentFilter.SelectedItem.ToString();
                var dept = dataManager.Departments.FirstOrDefault(d => d.Name == deptName);
                if (dept != null)
                {
                    openPositions = analysisService.GetOpenPositionsByDepartment(dept.Id);
                }
            }

            if (cmbLevelFilter.SelectedIndex > 0)
            {
                switch (cmbLevelFilter.SelectedIndex)
                {
                    case 1: openPositions = openPositions.Where(p => p.PositionLevel >= 1 && p.PositionLevel <= 2).ToList(); break;
                    case 2: openPositions = openPositions.Where(p => p.PositionLevel >= 3 && p.PositionLevel <= 4).ToList(); break;
                    case 3: openPositions = openPositions.Where(p => p.PositionLevel >= 5).ToList(); break;
                }
            }

            foreach (var position in openPositions)
            {
                var dept = dataManager.Departments.FirstOrDefault(d => d.Id == position.DepartmentId);
                var displayText = $"{position.Name} - {dept?.Name ?? "N/A"} (Level {position.PositionLevel}) - {position.NumOpenPositions} openings";
                cmbPosition.Items.Add(new { DisplayText = displayText, Position = position });
            }

            if (cmbPosition.Items.Count > 0)
            {
                cmbPosition.SelectedIndex = 0;
            }
        }

        private void ShowWelcomeMessage()
        {
            flowLayout.Controls.Clear();

            var welcomeLabel = new Label
            {
                Text = "Select a position and click 'Analyze Position' to see internal candidates and external hiring comparison.",
                Font = new Font("Segoe UI", 12),
                AutoSize = true,
                Margin = new Padding(10),
                ForeColor = Color.Gray
            };
            flowLayout.Controls.Add(welcomeLabel);
        }

        private void BtnAnalyze_Click(object sender, EventArgs e)
        {
            if (cmbPosition.SelectedItem == null)
            {
                MessageBox.Show("Please select a position to analyze.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                var selectedItem = (dynamic)cmbPosition.SelectedItem;
                Position position = selectedItem.Position;

                // Check if position has required skills
                var requiredSkills = dataManager.PositionRequiredSkills.Where(prs => prs.PositionId == position.Id).ToList();
                if (requiredSkills.Count == 0)
                {
                    MessageBox.Show("This position has no required skills defined. Please define required skills first.",
                        "No Required Skills", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                decimal trainingCost = numTrainingCost.Value;

                // Disable button during analysis
                btnAnalyze.Enabled = false;
                btnAnalyze.Text = "Analyzing...";
                Application.DoEvents();

                var result = analysisService.AnalyzePositionCandidates(position.Id, trainingCost);

                DisplayResults(result);

                // Re-enable button
                btnAnalyze.Enabled = true;
                btnAnalyze.Text = "Analyze Position";
            }
            catch (Exception ex)
            {
                btnAnalyze.Enabled = true;
                btnAnalyze.Text = "Analyze Position";
                MessageBox.Show($"Error during analysis: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayResults(EmploymentAnalysisResult result)
        {
            try
            {
                flowLayout.Controls.Clear();
                flowLayout.SuspendLayout();

                // Get proper width for panels
                int panelWidth = flowLayout.ClientSize.Width - 30; // Account for scrollbar and padding

                // Position Info Section
                var posInfoPanel = CreateFlowSectionPanel("Position Information", 190, panelWidth);

                var dept = dataManager.Departments.FirstOrDefault(d => d.Id == result.Position.DepartmentId);
                var reqSkillsCount = dataManager.PositionRequiredSkills.Count(prs => prs.PositionId == result.Position.Id);

                lblPositionInfo = new Label
                {
                    Text = $"Position: {result.Position.Name}\n" +
                           $"Department: {dept?.Name ?? "N/A"}\n" +
                           $"Level: {result.Position.PositionLevel}\n" +
                           $"Salary Range: {result.Position.MinSalary:C} - {result.Position.MaxSalary:C}\n" +
                           $"Required Skills: {reqSkillsCount}\n" +
                           $"Open Positions: {result.Position.NumOpenPositions}",
                    Dock = DockStyle.Fill,
                    Padding = new Padding(15, 35, 15, 10),
                    Font = new Font("Segoe UI", 10)
                };
                posInfoPanel.Controls.Add(lblPositionInfo);
                flowLayout.Controls.Add(posInfoPanel);

                // External Hiring Option
                var externalPanel = CreateFlowSectionPanel("External Hiring Option", 130, panelWidth);

                lblExternalCost = new Label
                {
                    Text = $"Hiring Cost: {result.ExternalOption.HiringCost:C}\n" +
                           $"Starting Salary: {result.ExternalOption.StartingSalary:C}\n" +
                           $"Total First Year Cost: {result.ExternalOption.TotalCost:C}",
                    Dock = DockStyle.Fill,
                    Padding = new Padding(15, 35, 15, 10),
                    Font = new Font("Segoe UI", 10, FontStyle.Bold),
                    ForeColor = Color.DarkRed
                };
                externalPanel.Controls.Add(lblExternalCost);
                flowLayout.Controls.Add(externalPanel);

                // Internal Candidates Section
                var candidatesPanel = CreateFlowSectionPanel($"Top Internal Candidates ({result.InternalCandidates.Count} found)", 400, panelWidth);

                if (result.InternalCandidates.Count == 0)
                {
                    var noResults = new Label
                    {
                        Text = "No internal candidates found meeting the minimum 70% skill match requirement.",
                        Dock = DockStyle.Fill,
                        Padding = new Padding(15, 40, 15, 10),
                        Font = new Font("Segoe UI", 10),
                        ForeColor = Color.OrangeRed
                    };
                    candidatesPanel.Controls.Add(noResults);
                }
                else
                {
                    gridCandidates = new DataGridView
                    {
                        Dock = DockStyle.Fill,
                        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                        MultiSelect = false,
                        ReadOnly = true,
                        AllowUserToAddRows = false,
                        BackgroundColor = Color.White,
                        BorderStyle = BorderStyle.FixedSingle
                    };

                    var candidateData = result.InternalCandidates.Select(c => new
                    {
                        Name = c.Employee.FullName,
                        CurrentPosition = c.CurrentPositionName,
                        CurrentSalary = c.CurrentSalary.ToString("C"),
                        Score = c.TotalScore.ToString("F2"),
                        MatchPercent = c.MatchPercentage.ToString("F1") + "%",
                        MatchingSkills = $"{c.MatchingSkillsCount}/{c.RequiredSkillsCount}",
                        AvgGap = c.AverageSkillGap.ToString("F2"),
                        TrainingCost = c.EstimatedTrainingCost.ToString("C"),
                        TotalCost = (c.EstimatedTrainingCost + c.CurrentSalary).ToString("C")
                    }).ToList();

                    gridCandidates.DataSource = candidateData;
                    gridCandidates.SelectionChanged += (s, ev) => ShowCandidateDetails(result);

                    var gridContainer = new Panel
                    {
                        Dock = DockStyle.Fill,
                        Padding = new Padding(10, 40, 10, 10)
                    };
                    gridContainer.Controls.Add(gridCandidates);
                    candidatesPanel.Controls.Add(gridContainer);
                }

                flowLayout.Controls.Add(candidatesPanel);

                // Candidate Details Panel (only if there are candidates)
                if (result.InternalCandidates.Count > 0)
                {
                    var detailsPanel = CreateFlowSectionPanel("Candidate Details", 300, panelWidth);
                    detailsPanel.Name = "detailsPanel";
                    detailsPanel.AutoScroll = true;

                    flowLayout.Controls.Add(detailsPanel);

                    // Force selection of first row and display details
                    if (gridCandidates.Rows.Count > 0)
                    {
                        gridCandidates.Rows[0].Selected = true;
                        ShowCandidateDetails(result);
                    }
                }

                flowLayout.ResumeLayout();
                flowLayout.Refresh();
            }
            catch (Exception ex)
            {
                flowLayout.ResumeLayout();
                MessageBox.Show($"Error displaying results: {ex.Message}\n\nStack Trace:\n{ex.StackTrace}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateFlowSectionPanel(string title, int height, int width)
        {
            var panel = new Panel
            {
                Width = width,
                Height = height,
                BorderStyle = BorderStyle.FixedSingle,
                BackColor = Color.White,
                Margin = new Padding(0, 0, 0, 10)
            };

            // Add title label
            var titleLabel = new Label
            {
                Text = title,
                Location = new Point(10, 5),
                AutoSize = true,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                ForeColor = Color.DarkBlue
            };
            panel.Controls.Add(titleLabel);

            return panel;
        }

        private void EmploymentAnalysisForm_Resize(object sender, EventArgs e)
        {
            try
            {
                if (flowLayout != null && flowLayout.Controls.Count > 0)
                {
                    int newWidth = flowLayout.ClientSize.Width - 30;

                    foreach (Control control in flowLayout.Controls)
                    {
                        if (control is Panel panel)
                        {
                            panel.Width = newWidth;
                        }
                    }
                }
            }
            catch
            {
                // Ignore resize errors
            }
        }

        private void ShowCandidateDetails(EmploymentAnalysisResult result)
        {
            try
            {
                if (gridCandidates == null || gridCandidates.SelectedRows.Count == 0) return;

                var selectedRow = gridCandidates.SelectedRows[0];
                var candidateName = selectedRow.Cells["Name"].Value?.ToString();
                if (string.IsNullOrEmpty(candidateName)) return;

                var candidate = result.InternalCandidates.FirstOrDefault(c => c.Employee.FullName == candidateName);
                if (candidate == null) return;

                Panel detailsPanel = null;
                foreach (Control ctrl in flowLayout.Controls)
                {
                    if (ctrl.Name == "detailsPanel" && ctrl is Panel)
                    {
                        detailsPanel = ctrl as Panel;
                        break;
                    }
                }

                if (detailsPanel == null) return;

                detailsPanel.Controls.Clear();
                int yPos = 30;

                // Matching Skills
                if (candidate.MatchingSkills.Any())
                {
                    var lblMatching = new Label
                    {
                        Text = "✓ Matching Skills:",
                        Location = new Point(20, yPos),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        ForeColor = Color.Green
                    };
                    detailsPanel.Controls.Add(lblMatching);
                    yPos += 25;

                    foreach (var skill in candidate.MatchingSkills)
                    {
                        var status = skill.MeetsRequirement ? "✓" : "⚠";
                        var color = skill.MeetsRequirement ? Color.Green : Color.Orange;
                        var lblSkill = new Label
                        {
                            Text = $"  {status} {skill.SkillName}: Level {skill.CurrentLevel}/{skill.RequiredLevel}",
                            Location = new Point(40, yPos),
                            AutoSize = true,
                            Font = new Font("Segoe UI", 9),
                            ForeColor = color
                        };
                        detailsPanel.Controls.Add(lblSkill);
                        yPos += 20;
                    }
                }

                yPos += 10;

                // Skill Gaps
                if (candidate.SkillGaps.Any())
                {
                    var lblGaps = new Label
                    {
                        Text = "✗ Skill Gaps (Training Needed):",
                        Location = new Point(20, yPos),
                        AutoSize = true,
                        Font = new Font("Segoe UI", 10, FontStyle.Bold),
                        ForeColor = Color.Red
                    };
                    detailsPanel.Controls.Add(lblGaps);
                    yPos += 25;

                    foreach (var gap in candidate.SkillGaps)
                    {
                        var gapText = gap.IsMissing ?
                            $"  ✗ {gap.SkillName}: MISSING (need Level {gap.RequiredLevel}) - Est. Cost: {gap.LevelGap * result.TrainingCostPerLevel:C}" :
                            $"  ⚠ {gap.SkillName}: Level {gap.CurrentLevel}/{gap.RequiredLevel} (gap: {gap.LevelGap}) - Est. Cost: {gap.LevelGap * result.TrainingCostPerLevel:C}";

                        var lblGap = new Label
                        {
                            Text = gapText,
                            Location = new Point(40, yPos),
                            AutoSize = true,
                            Font = new Font("Segoe UI", 9),
                            ForeColor = gap.IsMissing ? Color.DarkRed : Color.OrangeRed
                        };
                        detailsPanel.Controls.Add(lblGap);
                        yPos += 20;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error showing candidate details: {ex.Message}");
            }
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.ClientSize = new Size(1400, 800);
            this.Name = "EmploymentAnalysisForm";
            this.ResumeLayout(false);
        }
    }
}