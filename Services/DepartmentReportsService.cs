using System;
using System.Collections.Generic;
using System.Linq;
using SkillManagementSystem.Models;
using SkillManagementSystem.Services.DTOs;
using SkillManagementSystem.Utilities;

namespace SkillManagementSystem.Services
{
    public class DepartmentReportsService
    {
        private readonly DataManager _dataManager;

        public DepartmentReportsService(DataManager dataManager)
        {
            _dataManager = dataManager;
        }

        // DEPARTMENT SKILLS INVENTORY 

        public DepartmentSkillsInventoryReport GenerateSkillsInventoryReport(int departmentId)
        {
            var department = _dataManager.Departments.FirstOrDefault(d => d.Id == departmentId);
            if (department == null)
                throw new ArgumentException("Department not found");

            var report = new DepartmentSkillsInventoryReport
            {
                Department = department,
                GeneratedDate = DateTime.Now
            };

            // Get all active employees in department
            var deptEmployees = _dataManager.Employees
                .Where(e => e.DepartmentId == departmentId && e.Status == EmployeeStatus.Active)
                .ToList();

            report.TotalEmployees = deptEmployees.Count;

            // Get all skills in the department
            var deptSkillIds = deptEmployees
                .SelectMany(e => e.Skills?.Select(es => es.SkillId) ?? new List<int>())
                .Distinct()
                .ToList();

            report.TotalSkills = deptSkillIds.Count;

            // Calculate average proficiency
            var allSkillLevels = deptEmployees
                .SelectMany(e => e.Skills?.Select(es => (int)es.CurrentLevel) ?? new List<int>())
                .ToList();
            report.AverageProficiencyLevel = allSkillLevels.Any() ? allSkillLevels.Average() : 0;

            // Analyze each skill
            foreach (var skillId in deptSkillIds)
            {
                var skill = _dataManager.Skills.FirstOrDefault(s => s.Id == skillId);
                if (skill == null) continue;

                var detail = new SkillInventoryDetail
                {
                    SkillId = skillId,
                    SkillName = skill.Name
                };

                // Count employees at each level
                var employeesWithSkill = deptEmployees
                    .Where(e => e.Skills?.Any(es => es.SkillId == skillId) == true)
                    .ToList();

                // !!TRY TO FIND A BETTER WAY TO DO THIS !!

                foreach (var emp in employeesWithSkill)
                {
                    var empSkill = emp.Skills.First(es => es.SkillId == skillId);
                    switch (empSkill.CurrentLevel)
                    {
                        case SkillDegree.Developing:
                            detail.DevelopingCount++;
                            break;
                        case SkillDegree.Competent:
                            detail.CompetentCount++;
                            break;
                        case SkillDegree.Advanced:
                            detail.AdvancedCount++;
                            break;
                        case SkillDegree.Expert:
                            detail.ExpertCount++;
                            break;
                    }
                }

                detail.TotalEmployeesWithSkill = employeesWithSkill.Count;

                // Calculate department average for this skill
                var skillLevels = employeesWithSkill
                    .Select(e => (int)e.Skills.First(es => es.SkillId == skillId).CurrentLevel)
                    .ToList();
                detail.DepartmentAverageProficiency = skillLevels.Any() ? skillLevels.Average() : 0;

                // Calculate company average for comparison
                var allEmployeesWithSkill = _dataManager.Employees
                    .Where(e => e.Status == EmployeeStatus.Active &&
                                e.Skills?.Any(es => es.SkillId == skillId) == true)
                    .ToList();

                var companySkillLevels = allEmployeesWithSkill
                    .Select(e => (int)e.Skills.First(es => es.SkillId == skillId).CurrentLevel)
                    .ToList();
                detail.CompanyAverageProficiency = companySkillLevels.Any() ? companySkillLevels.Average() : 0;

                // Determine if critical skill
                detail.IsCriticalSkill = IsSkillCriticalForDepartment(skillId, departmentId);

                // Determine status
                if (detail.IsCriticalSkill && detail.TotalEmployeesWithSkill < 3)
                    detail.Status = "Critical";
                else if (detail.DepartmentAverageProficiency >= 4)
                    detail.Status = "Strong";
                else if (detail.DepartmentAverageProficiency >= 3)
                    detail.Status = "Adequate";
                else
                    detail.Status = "Weak";

                report.Skills.Add(detail);
            }

            // Sort by status (Critical first) then by skill name
            report.Skills = report.Skills
                .OrderBy(s => s.Status == "Critical" ? 0 : s.Status == "Weak" ? 1 : s.Status == "Adequate" ? 2 : 3)
                .ThenBy(s => s.SkillName)
                .ToList();

            return report;
        }

        private bool IsSkillCriticalForDepartment(int skillId, int departmentId)
        {
            // Check if skill is required by positions in this department
            var deptPositions = _dataManager.Positions.Where(p => p.DepartmentId == departmentId).Select(p => p.Id).ToList();
            var isRequiredByPosition = _dataManager.PositionRequiredSkills
                .Any(prs => deptPositions.Contains(prs.PositionId) && prs.SkillId == skillId);

            // Check if skill is required by processes assigned to department positions
            var processIds = _dataManager.PositionProcesses
                .Where(pp => deptPositions.Contains(pp.PositionId))
                .Select(pp => pp.ProcessId)
                .Distinct()
                .ToList();

            var isRequiredByProcess = _dataManager.ProcessRequiredSkills
                .Any(prs => processIds.Contains(prs.ProcessId) && prs.SkillId == skillId);

            return isRequiredByPosition || isRequiredByProcess;
        }

        // WORKFORCE COMPOSITION 

        public DepartmentWorkforceCompositionReport GenerateWorkforceCompositionReport(int departmentId)
        {
            var department = _dataManager.Departments.FirstOrDefault(d => d.Id == departmentId);
            if (department == null)
                throw new ArgumentException("Department not found");

            var report = new DepartmentWorkforceCompositionReport
            {
                Department = department,
                GeneratedDate = DateTime.Now
            };

            var allEmployees = _dataManager.Employees.Where(e => e.DepartmentId == departmentId).ToList();
            var activeEmployees = allEmployees.Where(e => e.Status == EmployeeStatus.Active).ToList();

            report.TotalEmployees = allEmployees.Count;
            report.ActiveEmployees = activeEmployees.Count;
            report.TerminatedEmployees = allEmployees.Count(e => e.Status == EmployeeStatus.Terminated);

            if (activeEmployees.Any())
            {
                report.TotalSalary = activeEmployees.Sum(e => e.CurrentSalary);
                report.AverageSalary = activeEmployees.Average(e => e.CurrentSalary);

                // Calculate average tenure
                var tenures = activeEmployees.Select(e => (DateTime.Now - e.HireDate).TotalDays / 365.25).ToList();
                report.AverageTenureYears = tenures.Average();
            }

            // Position Level Breakdown
            var deptPositions = _dataManager.Positions.Where(p => p.DepartmentId == departmentId).ToList();
            var levelGroups = deptPositions.GroupBy(p => p.PositionLevel);

            foreach (var levelGroup in levelGroups.OrderBy(g => g.Key))
            {
                var positions = levelGroup.ToList();
                var employees = activeEmployees.Where(e => positions.Any(p => p.Id == e.PositionId)).ToList();

                var breakdown = new PositionLevelBreakdown
                {
                    Level = levelGroup.Key,
                    LevelName = GetLevelName(levelGroup.Key),
                    EmployeeCount = employees.Count,
                    Capacity = positions.Sum(p => p.Capacity),
                    AverageSalary = employees.Any() ? employees.Average(e => e.CurrentSalary) : 0,
                    PositionNames = positions.Select(p => p.Name).ToList()
                };

                report.PositionLevels.Add(breakdown);
            }

            // Tenure Distribution
            var tenureBuckets = new[]
            {
                ("0-1 years", 0, 1),
                ("1-3 years", 1, 3),
                ("3-5 years", 3, 5),
                ("5-10 years", 5, 10),
                ("10+ years", 10, 100)
            };

            foreach (var (range, min, max) in tenureBuckets)
            {
                var count = activeEmployees.Count(e =>
                {
                    var years = (DateTime.Now - e.HireDate).TotalDays / 365.25;
                    return years >= min && years < max;
                });

                report.TenureDistribution.Add(new TenureBucket
                {
                    Range = range,
                    EmployeeCount = count,
                    Percentage = activeEmployees.Any() ? (double)count / activeEmployees.Count * 100 : 0
                });
            }

            // Salary Distribution
            var salaryBuckets = new[]
            {
                ("$0-$50k", 0m, 50000m),
                ("$50k-$75k", 50000m, 75000m),
                ("$75k-$100k", 75000m, 100000m),
                ("$100k-$150k", 100000m, 150000m),
                ("$150k+", 150000m, decimal.MaxValue)
            };

            foreach (var (range, min, max) in salaryBuckets)
            {
                var count = activeEmployees.Count(e => e.CurrentSalary >= min && e.CurrentSalary < max);

                report.SalaryDistribution.Add(new SalaryBucket
                {
                    Range = range,
                    EmployeeCount = count,
                    Percentage = activeEmployees.Any() ? (double)count / activeEmployees.Count * 100 : 0
                });
            }

            // Skills Diversity Index (unique skills / total employees * 100)
            var uniqueSkills = activeEmployees
                .SelectMany(e => e.Skills?.Select(es => es.SkillId) ?? new List<int>())
                .Distinct()
                .Count();
            report.SkillsDiversityIndex = activeEmployees.Any() ?
                Math.Min(100, (double)uniqueSkills / activeEmployees.Count * 20) : 0;

            return report;
        }

        private string GetLevelName(int level)
        {
            return level switch
            {
                1 => "Entry Level",
                2 => "Junior",
                3 => "Mid-Level",
                4 => "Senior",
                5 => "Lead/Principal",
                _ => $"Level {level}"
            };
        }

        // PROCESS CAPABILITY 

        public DepartmentProcessCapabilityReport GenerateProcessCapabilityReport(int departmentId)
        {
            var department = _dataManager.Departments.FirstOrDefault(d => d.Id == departmentId);
            if (department == null)
                throw new ArgumentException("Department not found");

            var report = new DepartmentProcessCapabilityReport
            {
                Department = department,
                GeneratedDate = DateTime.Now
            };

            // Get all processes assigned to positions in this department
            var deptPositions = _dataManager.Positions.Where(p => p.DepartmentId == departmentId).ToList();
            var processIds = _dataManager.PositionProcesses
                .Where(pp => deptPositions.Any(p => p.Id == pp.PositionId))
                .Select(pp => pp.ProcessId)
                .Distinct()
                .ToList();

            var processes = _dataManager.Processes.Where(p => processIds.Contains(p.Id)).ToList();
            report.TotalProcesses = processes.Count;

            foreach (var process in processes)
            {
                var detail = AnalyzeProcessCapability(process, deptPositions);
                report.Processes.Add(detail);

                // Count coverage types
                switch (detail.CoverageStatus)
                {
                    case "Full":
                        report.FullyCoveredProcesses++;
                        break;
                    case "Partial":
                        report.PartiallyCoveredProcesses++;
                        break;
                    case "None":
                        report.NoCoverageProcesses++;
                        break;
                }
            }

            if (report.TotalProcesses > 0)
            {
                report.OverallCoveragePercentage =
                    (double)report.FullyCoveredProcesses / report.TotalProcesses * 100;
            }

            // Sort by risk level
            report.Processes = report.Processes
                .OrderBy(p => p.RiskLevel == "Critical" ? 0 : p.RiskLevel == "High" ? 1 : p.RiskLevel == "Medium" ? 2 : 3)
                .ThenBy(p => p.Process.Name)
                .ToList();

            return report;
        }

        private ProcessCapabilityDetail AnalyzeProcessCapability(Process process, List<Position> positions)
        {
            var detail = new ProcessCapabilityDetail
            {
                Process = process
            };

            // Get positions assigned to this process
            var assignedPositionIds = _dataManager.PositionProcesses
                .Where(pp => pp.ProcessId == process.Id && positions.Any(p => p.Id == pp.PositionId))
                .Select(pp => pp.PositionId)
                .ToList();

            var assignedPositions = positions.Where(p => assignedPositionIds.Contains(p.Id)).ToList();
            detail.AssignedPositionNames = assignedPositions.Select(p => p.Name).ToList();

            // Target workers = sum of aimed workers from position processes
            var positionProcesses = _dataManager.PositionProcesses
                .Where(pp => pp.ProcessId == process.Id && assignedPositionIds.Contains(pp.PositionId))
                .ToList();
            detail.TargetWorkers = process.AimedNumberOfWorkers;

            // Get required skills for process
            var requiredSkills = _dataManager.ProcessRequiredSkills
                .Where(prs => prs.ProcessId == process.Id)
                .ToList();

            // Find capable employees
            var allDeptEmployees = _dataManager.Employees
                .Where(e => assignedPositions.Any(p => p.Id == e.PositionId) && e.Status == EmployeeStatus.Active)
                .ToList();

            var capableEmployees = new List<Employee>();
            foreach (var emp in allDeptEmployees)
            {
                bool canPerform = requiredSkills.All(reqSkill =>
                    emp.Skills?.Any(empSkill =>
                        empSkill.SkillId == reqSkill.SkillId &&
                        (int)empSkill.CurrentLevel >= reqSkill.RequiredLevel) == true);

                if (canPerform)
                {
                    capableEmployees.Add(emp);
                }
            }

            detail.CurrentCapableWorkers = capableEmployees.Count;
            detail.CapableEmployeeNames = capableEmployees.Select(e => e.FullName).ToList();
            detail.WorkerGap = Math.Max(0, detail.TargetWorkers - detail.CurrentCapableWorkers);

            // Determine coverage status and risk level
            if (detail.CurrentCapableWorkers == 0)
            {
                detail.CoverageStatus = "None";
                detail.RiskLevel = "Critical";
            }
            else if (detail.CurrentCapableWorkers == 1)
            {
                detail.CoverageStatus = "Partial";
                detail.RiskLevel = "High";
            }
            else if (detail.CurrentCapableWorkers < detail.TargetWorkers)
            {
                detail.CoverageStatus = "Partial";
                detail.RiskLevel = "Medium";
            }
            else
            {
                detail.CoverageStatus = "Full";
                detail.RiskLevel = "Low";
            }

            // Identify missing skills
            foreach (var reqSkill in requiredSkills)
            {
                var skill = _dataManager.Skills.FirstOrDefault(s => s.Id == reqSkill.SkillId);
                if (skill == null) continue;

                var employeesWithSkill = allDeptEmployees
                    .Count(e => e.Skills?.Any(es => es.SkillId == reqSkill.SkillId) == true);

                var employeesAtLevel = allDeptEmployees
                    .Count(e => e.Skills?.Any(es =>
                        es.SkillId == reqSkill.SkillId &&
                        (int)es.CurrentLevel >= reqSkill.RequiredLevel) == true);

                if (employeesAtLevel < detail.TargetWorkers)
                {
                    detail.MissingSkills.Add(new MissingSkillForProcess
                    {
                        SkillName = skill.Name,
                        RequiredLevel = reqSkill.RequiredLevel,
                        EmployeesWithSkill = employeesWithSkill,
                        EmployeesAtRequiredLevel = employeesAtLevel
                    });
                }
            }

            return detail;
        }

        public DepartmentTrainingNeedsReport GenerateTrainingNeedsReport(int departmentId, decimal trainingCostPerLevel = 5000m)
        {
            var department = _dataManager.Departments.FirstOrDefault(d => d.Id == departmentId);
            if (department == null)
                throw new ArgumentException("Department not found");

            var report = new DepartmentTrainingNeedsReport
            {
                Department = department,
                GeneratedDate = DateTime.Now
            };

            var deptEmployees = _dataManager.Employees
                .Where(e => e.DepartmentId == departmentId && e.Status == EmployeeStatus.Active)
                .ToList();

            var deptPositions = _dataManager.Positions.Where(p => p.DepartmentId == departmentId).ToList();

            // Get all skills required by positions in department
            var positionSkillNeeds = GetPositionSkillNeeds(deptPositions, deptEmployees, trainingCostPerLevel);

            // Get all skills required by processes
            var processSkillNeeds = GetProcessSkillNeeds(deptPositions, deptEmployees, trainingCostPerLevel);

            // Merge and deduplicate training needs
            var allNeeds = MergeTrainingNeeds(positionSkillNeeds, processSkillNeeds);

            report.TrainingNeeds = allNeeds
                .OrderBy(n => n.Priority == "Critical" ? 0 : n.Priority == "High" ? 1 : n.Priority == "Medium" ? 2 : 3)
                .ThenByDescending(n => n.EmployeesNeedingTraining)
                .ToList();

            report.TotalSkillGaps = report.TrainingNeeds.Count;
            report.CriticalGaps = report.TrainingNeeds.Count(n => n.Priority == "Critical");
            report.HighPriorityGaps = report.TrainingNeeds.Count(n => n.Priority == "High");
            report.MediumPriorityGaps = report.TrainingNeeds.Count(n => n.Priority == "Medium");
            report.EstimatedTotalTrainingCost = report.TrainingNeeds.Sum(n => n.EstimatedCost);

            // Generate recommended trainings
            report.RecommendedTrainings = GenerateRecommendedTrainings(report.TrainingNeeds, deptEmployees);
            report.EstimatedTotalTrainingHours = report.RecommendedTrainings.Sum(rt =>
                rt.Training.DurationHours * rt.EligibleEmployees);

            return report;
        }

        private List<TrainingNeedDetail> GetPositionSkillNeeds(List<Position> positions, List<Employee> employees, decimal costPerLevel)
        {
            var needs = new List<TrainingNeedDetail>();

            foreach (var position in positions)
            {
                var requiredSkills = _dataManager.PositionRequiredSkills
                    .Where(prs => prs.PositionId == position.Id)
                    .ToList();

                var positionEmployees = employees.Where(e => e.PositionId == position.Id).ToList();

                foreach (var reqSkill in requiredSkills)
                {
                    var skill = _dataManager.Skills.FirstOrDefault(s => s.Id == reqSkill.SkillId);
                    if (skill == null) continue;

                    var employeesNeedingTraining = positionEmployees.Count(e =>
                        e.Skills == null ||
                        !e.Skills.Any(es => es.SkillId == reqSkill.SkillId && (int)es.CurrentLevel >= reqSkill.RequiredLevel));

                    if (employeesNeedingTraining > 0)
                    {
                        var existingNeed = needs.FirstOrDefault(n => n.SkillId == reqSkill.SkillId);
                        if (existingNeed != null)
                        {
                            existingNeed.EmployeesNeedingTraining = Math.Max(existingNeed.EmployeesNeedingTraining, employeesNeedingTraining);
                            existingNeed.PositionsRequiring++;
                        }
                        else
                        {
                            needs.Add(new TrainingNeedDetail
                            {
                                SkillId = reqSkill.SkillId,
                                SkillName = skill.Name,
                                EmployeesNeedingTraining = employeesNeedingTraining,
                                PositionsRequiring = 1,
                                EstimatedCost = employeesNeedingTraining * reqSkill.RequiredLevel * costPerLevel,
                                Priority = reqSkill.IsMandatory ? "High" : "Medium",
                                Reason = $"Required for {position.Name} position"
                            });
                        }
                    }
                }
            }

            return needs;
        }

        private List<TrainingNeedDetail> GetProcessSkillNeeds(List<Position> positions, List<Employee> employees, decimal costPerLevel)
        {
            var needs = new List<TrainingNeedDetail>();

            var processIds = _dataManager.PositionProcesses
                .Where(pp => positions.Any(p => p.Id == pp.PositionId))
                .Select(pp => pp.ProcessId)
                .Distinct()
                .ToList();

            foreach (var processId in processIds)
            {
                var process = _dataManager.Processes.FirstOrDefault(p => p.Id == processId);
                if (process == null) continue;

                var requiredSkills = _dataManager.ProcessRequiredSkills
                    .Where(prs => prs.ProcessId == processId)
                    .ToList();

                var positionProcesses = _dataManager.PositionProcesses
                    .Where(pp => pp.ProcessId == processId && positions.Any(p => p.Id == pp.PositionId))
                    .ToList();

                var targetWorkers = process.AimedNumberOfWorkers;
                var assignedEmployees = employees.Where(e => positionProcesses.Any(pp => pp.PositionId == e.PositionId)).ToList();

                foreach (var reqSkill in requiredSkills)
                {
                    var skill = _dataManager.Skills.FirstOrDefault(s => s.Id == reqSkill.SkillId);
                    if (skill == null) continue;

                    var capableEmployees = assignedEmployees.Count(e =>
                        e.Skills?.Any(es => es.SkillId == reqSkill.SkillId && (int)es.CurrentLevel >= reqSkill.RequiredLevel) == true);

                    var gap = Math.Max(0, targetWorkers - capableEmployees);

                    if (gap > 0)
                    {
                        var existingNeed = needs.FirstOrDefault(n => n.SkillId == reqSkill.SkillId);
                        if (existingNeed != null)
                        {
                            existingNeed.EmployeesNeedingTraining += gap;
                            existingNeed.ProcessesImpacted++;
                        }
                        else
                        {
                            var priority = capableEmployees == 0 ? "Critical" : capableEmployees == 1 ? "High" : "Medium";

                            needs.Add(new TrainingNeedDetail
                            {
                                SkillId = reqSkill.SkillId,
                                SkillName = skill.Name,
                                EmployeesNeedingTraining = gap,
                                ProcessesImpacted = 1,
                                EstimatedCost = gap * reqSkill.RequiredLevel * costPerLevel,
                                Priority = priority,
                                Reason = $"Required for {process.Name} process"
                            });
                        }
                    }
                }
            }

            return needs;
        }

        private List<TrainingNeedDetail> MergeTrainingNeeds(List<TrainingNeedDetail> positionNeeds, List<TrainingNeedDetail> processNeeds)
        {
            var merged = new Dictionary<int, TrainingNeedDetail>();

            foreach (var need in positionNeeds.Concat(processNeeds))
            {
                if (merged.ContainsKey(need.SkillId))
                {
                    var existing = merged[need.SkillId];
                    existing.EmployeesNeedingTraining = Math.Max(existing.EmployeesNeedingTraining, need.EmployeesNeedingTraining);
                    existing.PositionsRequiring += need.PositionsRequiring;
                    existing.ProcessesImpacted += need.ProcessesImpacted;
                    existing.EstimatedCost += need.EstimatedCost;

                    // Upgrade priority if needed
                    if ((need.Priority == "Critical") ||
                        (need.Priority == "High" && existing.Priority != "Critical"))
                    {
                        existing.Priority = need.Priority;
                    }

                    if (!existing.Reason.Contains(need.Reason))
                    {
                        existing.Reason += "; " + need.Reason;
                    }
                }
                else
                {
                    merged[need.SkillId] = need;
                }
            }

            return merged.Values.ToList();
        }

        private List<RecommendedTraining> GenerateRecommendedTrainings(List<TrainingNeedDetail> needs, List<Employee> employees)
        {
            var recommendations = new List<RecommendedTraining>();

            foreach (var training in _dataManager.Trainings)
            {
                var skillsTaught = _dataManager.TrainingSkills
                    .Where(ts => ts.TrainingId == training.Id)
                    .Select(ts => ts.SkillId)
                    .ToList();

                if (!skillsTaught.Any()) continue;

                // Find which needs this training addresses
                var addressedNeeds = needs.Where(n => skillsTaught.Contains(n.SkillId)).ToList();
                if (!addressedNeeds.Any()) continue;

                // Check prerequisites and find eligible employees
                var eligibleCount = CountEligibleEmployees(training, employees);

                var recommendation = new RecommendedTraining
                {
                    Training = training,
                    EligibleEmployees = eligibleCount,
                    SkillsAddressed = addressedNeeds.Select(n => n.SkillName).ToList(),
                    GapsClosed = addressedNeeds.Count,
                    ProcessesEnabled = addressedNeeds.Sum(n => n.ProcessesImpacted),
                    Priority = addressedNeeds.Any(n => n.Priority == "Critical") ? "Critical" :
                              addressedNeeds.Any(n => n.Priority == "High") ? "High" : "Medium"
                };

                // Calculate ROI (gaps closed * processes enabled / cost)
                var totalImpact = recommendation.GapsClosed * recommendation.ProcessesEnabled;
                var costPerPerson = training.CostType == CostType.PerAttendee ? training.Cost : training.Cost / Math.Max(1, eligibleCount);
                recommendation.ROI = eligibleCount > 0 ? (decimal)(totalImpact / (double)costPerPerson) : 0;

                recommendations.Add(recommendation);
            }

            return recommendations
                .OrderByDescending(r => r.ROI)
                .ThenBy(r => r.Priority == "Critical" ? 0 : r.Priority == "High" ? 1 : 2)
                .ToList();
        }

        private int CountEligibleEmployees(Training training, List<Employee> employees)
        {
            var prereqSkills = _dataManager.TrainingPrerequisiteSkills
                .Where(tps => tps.TrainingId == training.Id)
                .ToList();

            var prereqTrainings = _dataManager.TrainingPrerequisiteTrainings
                .Where(tpt => tpt.TrainingId == training.Id)
                .ToList();

            return employees.Count(emp => MeetsTrainingPrerequisites(emp, prereqSkills, prereqTrainings));
        }

        private bool MeetsTrainingPrerequisites(Employee employee,
            List<TrainingPrerequisiteSkill> prereqSkills,
            List<TrainingPrerequisiteTraining> prereqTrainings)
        {
            // Check skill prerequisites
            foreach (var prereq in prereqSkills)
            {
                var hasSkill = employee.Skills?.Any(es =>
                    es.SkillId == prereq.SkillId &&
                    (int)es.CurrentLevel >= prereq.MinimumLevel) == true;

                if (!hasSkill) return false;
            }

            // Check training prerequisites also need to be checked

            //!! CREATE AND INSERT TrainingHistory TABLE!!

            return true;
        }

        // COST ANALYSIS

        public DepartmentCostAnalysisReport GenerateCostAnalysisReport(int departmentId, DateTime? periodStart = null, DateTime? periodEnd = null)
        {
            var department = _dataManager.Departments.FirstOrDefault(d => d.Id == departmentId);
            if (department == null)
                throw new ArgumentException("Department not found");

            periodStart = periodStart ?? DateTime.Now.AddMonths(-12);
            periodEnd = periodEnd ?? DateTime.Now;

            var report = new DepartmentCostAnalysisReport
            {
                Department = department,
                GeneratedDate = DateTime.Now,
                PeriodStart = periodStart.Value,
                PeriodEnd = periodEnd.Value
            };

            var activeEmployees = _dataManager.Employees
                .Where(e => e.DepartmentId == departmentId && e.Status == EmployeeStatus.Active)
                .ToList();

            // Payroll Costs
            report.TotalPayroll = activeEmployees.Sum(e => e.CurrentSalary);
            report.AverageSalaryPerEmployee = activeEmployees.Any() ? activeEmployees.Average(e => e.CurrentSalary) : 0;

            // Training Costs (estimate based on trainings and employees)
            report.TrainingCosts = CalculateTrainingCosts(departmentId);
            report.TotalTrainingInvestment = report.TrainingCosts.Sum(tc => tc.TotalCost);
            report.TrainingCostPerEmployee = activeEmployees.Any() ?
                report.TotalTrainingInvestment / activeEmployees.Count : 0;
            report.TotalTrainingHours = report.TrainingCosts.Sum(tc => tc.TotalHours);

            // Hiring Costs
            var newHires = _dataManager.Employees
                .Where(e => e.DepartmentId == departmentId &&
                           e.HireDate >= periodStart &&
                           e.HireDate <= periodEnd)
                .ToList();

            report.NewHiresCount = newHires.Count;
            if (newHires.Any())
            {
                var positions = _dataManager.Positions.Where(p => newHires.Any(nh => nh.PositionId == p.Id)).ToList();
                report.TotalHiringCosts = positions.Sum(p => p.HiringCost);
                report.AverageCostPerHire = report.TotalHiringCosts / newHires.Count;
            }

            // Process Costs
            report.ProcessCosts = CalculateProcessCosts(departmentId);

            // Projections
            var monthsInPeriod = ((periodEnd.Value - periodStart.Value).Days / 30.0);
            if (monthsInPeriod > 0)
            {
                var totalCost = report.TotalPayroll + report.TotalTrainingInvestment + report.TotalHiringCosts;
                report.ProjectedAnnualCost = totalCost / (decimal)monthsInPeriod * 12;
            }

            return report;
        }

        private List<TrainingCostDetail> CalculateTrainingCosts(int departmentId)
        {
            var costs = new List<TrainingCostDetail>();

            // INSERT TrainingHistory TABLE HERE TOO!!!!

            var deptEmployees = _dataManager.Employees
                .Where(e => e.DepartmentId == departmentId && e.Status == EmployeeStatus.Active)
                .ToList();

            foreach (var training in _dataManager.Trainings)
            {
                var eligibleCount = CountEligibleEmployees(training, deptEmployees);

                // Estimate that 20% of eligible employees take the training per year
                var estimatedParticipants = (int)(eligibleCount * 0.2);

                if (estimatedParticipants > 0)
                {
                    var totalCost = training.CostType == CostType.PerAttendee ?
                        training.Cost * estimatedParticipants :
                        training.Cost;

                    var skillNames = _dataManager.TrainingSkills
                        .Where(ts => ts.TrainingId == training.Id)
                        .Select(ts => _dataManager.Skills.FirstOrDefault(s => s.Id == ts.SkillId)?.Name ?? "Unknown")
                        .ToList();

                    costs.Add(new TrainingCostDetail
                    {
                        TrainingName = training.Name,
                        EmployeesCompleted = estimatedParticipants,
                        TotalCost = totalCost,
                        TotalHours = training.DurationHours * estimatedParticipants,
                        SkillsGained = skillNames
                    });
                }
            }

            return costs;
        }

        private List<ProcessCostDetail> CalculateProcessCosts(int departmentId)
        {
            var costs = new List<ProcessCostDetail>();

            var deptPositions = _dataManager.Positions.Where(p => p.DepartmentId == departmentId).ToList();
            var processIds = _dataManager.PositionProcesses
                .Where(pp => deptPositions.Any(p => p.Id == pp.PositionId))
                .Select(pp => pp.ProcessId)
                .Distinct()
                .ToList();

            foreach (var processId in processIds)
            {
                var process = _dataManager.Processes.FirstOrDefault(p => p.Id == processId);
                if (process == null) continue;

                var capability = AnalyzeProcessCapability(process, deptPositions);

                if (capability.CurrentCapableWorkers > 0)
                {
                    var capableEmployees = _dataManager.Employees
                        .Where(e => capability.CapableEmployeeNames.Contains(e.FullName))
                        .ToList();

                    var avgSalary = capableEmployees.Any() ? capableEmployees.Average(e => e.CurrentSalary) : 0;

                    costs.Add(new ProcessCostDetail
                    {
                        ProcessName = process.Name,
                        CapableWorkers = capability.CurrentCapableWorkers,
                        CostToMaintainCapability = avgSalary * capability.CurrentCapableWorkers
                        
                    });
                }
            }

            return costs;
        }
    }
}