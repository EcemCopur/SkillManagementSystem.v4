using System;
using System.Collections.Generic;
using System.Linq;
using SkillManagementSystem.Models;
using SkillManagementSystem.Services.DTOs;
using SkillManagementSystem.Utilities;

namespace SkillManagementSystem.Services
{
    public class DashboardService

    {
        //CRETAE TIME FILTER TO DECIDE DATE RANGE FOR PIPELINE AND TRENDS!!

        private readonly DataManager _dataManager;
        private readonly DepartmentReportsService _reportsService;

        public DashboardService(DataManager dataManager)
        {
            _dataManager = dataManager;
            _reportsService = new DepartmentReportsService(dataManager);
        }

        public DashboardData GenerateDashboard()
        {
            var dashboard = new DashboardData
            {
                GeneratedDate = DateTime.Now
            };

            dashboard.WorkforceHealth = CalculateWorkforceHealth();
            dashboard.TrainingInvestment = CalculateTrainingInvestment();
            dashboard.RiskIndicators = CalculateRiskIndicators();
            dashboard.RecruitmentStatus = CalculateRecruitmentStatus();

            dashboard.SkillsDistribution = GetSkillsDistribution();
            dashboard.DepartmentCapabilities = GetDepartmentCapabilities();
            dashboard.TrainingPipeline = GetTrainingPipeline();
            dashboard.VacancyTrends = GetVacancyTrends();

            return dashboard;
        }

        private WorkforceHealthMetrics CalculateWorkforceHealth()
        {
            var metrics = new WorkforceHealthMetrics();

            var activeEmployees = _dataManager.Employees.Where(e => e.Status == EmployeeStatus.Active).ToList();
            metrics.TotalEmployees = activeEmployees.Count;

            metrics.TotalCapacity = _dataManager.Positions.Sum(p => p.Capacity);
            metrics.CapacityUtilization = metrics.TotalCapacity > 0 ?
                (double)metrics.TotalEmployees / metrics.TotalCapacity * 100 : 0;

            // Calculate skills coverage
            var allRequiredSkills = _dataManager.PositionRequiredSkills
                .Select(prs => prs.SkillId)
                .Distinct()
                .ToList();

            var coveredSkills = 0;
            foreach (var skillId in allRequiredSkills)
            {
                var hasSkill = activeEmployees.Any(e =>
                    e.Skills?.Any(es => es.SkillId == skillId) == true);
                if (hasSkill) coveredSkills++;
            }

            metrics.SkillsCoveragePercentage = allRequiredSkills.Any() ?
                (double)coveredSkills / allRequiredSkills.Count * 100 : 100;

            // Critical skill gaps (skills with < 3 employees)
            metrics.CriticalSkillGaps = allRequiredSkills.Count(skillId =>
            {
                var employeeCount = activeEmployees.Count(e =>
                    e.Skills?.Any(es => es.SkillId == skillId && (int)es.CurrentLevel >= 3) == true);
                return employeeCount < 3;
            });

            // Determine overall health status
            if (metrics.SkillsCoveragePercentage >= 95 && metrics.CriticalSkillGaps == 0)
                metrics.HealthStatus = "Excellent";
            else if (metrics.SkillsCoveragePercentage >= 85 && metrics.CriticalSkillGaps <= 2)
                metrics.HealthStatus = "Good";
            else if (metrics.SkillsCoveragePercentage >= 70)
                metrics.HealthStatus = "Fair";
            else
                metrics.HealthStatus = "Poor";

            return metrics;
        }

        private TrainingInvestmentMetrics CalculateTrainingInvestment()
        {
            var metrics = new TrainingInvestmentMetrics();

            // Estimate training investment (since we don't have historical data)
            var activeEmployees = _dataManager.Employees.Where(e => e.Status == EmployeeStatus.Active).ToList();
            var allTrainings = _dataManager.Trainings.ToList();

            // Estimate 30% of employees in some form of training
            metrics.EmployeesInTraining = (int)(activeEmployees.Count * 0.3);

            // Estimate budget spent
            foreach (var training in allTrainings)
            {
                var eligibleCount = activeEmployees.Count * 0.2; // 20% eligible
                var cost = training.CostType == CostType.PerAttendee ?
                    training.Cost * (decimal)eligibleCount :
                    training.Cost;
                metrics.TotalBudgetSpent += cost * 0.3m; // 30% completion rate
            }

            // Average hours per employee
            var totalHours = allTrainings.Sum(t => t.DurationHours) * 0.3; // 30% completion
            metrics.AverageHoursPerEmployee = activeEmployees.Any() ?
                totalHours / activeEmployees.Count : 0;

            // Completed trainings (estimate)
            metrics.TrainingsCompleted = (int)(allTrainings.Count * 0.3);

            // Skills improved (estimate based on training skills)
            metrics.SkillsImproved = _dataManager.TrainingSkills
                .Select(ts => ts.SkillId)
                .Distinct()
                .Count();

            return metrics;
        }

        private RiskIndicators CalculateRiskIndicators()
        {
            var indicators = new RiskIndicators();

            var activeEmployees = _dataManager.Employees.Where(e => e.Status == EmployeeStatus.Active).ToList();

            // Single point of failure processes
            var allProcesses = _dataManager.Processes.ToList();
            foreach (var process in allProcesses)
            {
                var requiredSkills = _dataManager.ProcessRequiredSkills
                    .Where(prs => prs.ProcessId == process.Id)
                    .ToList();

                var capableEmployees = activeEmployees.Count(emp =>
                    requiredSkills.All(reqSkill =>
                        emp.Skills?.Any(es =>
                            es.SkillId == reqSkill.SkillId &&
                            (int)es.CurrentLevel >= reqSkill.RequiredLevel) == true));

                if (capableEmployees == 1)
                    indicators.SinglePointOfFailureProcesses++;
                else if (capableEmployees == 0)
                    indicators.ProcessesAtRisk++;
            }

            // Positions with zero internal candidates
            var openPositions = _dataManager.Positions.Where(p => p.NumOpenPositions > 0).ToList();
            foreach (var position in openPositions)
            {
                var requiredSkills = _dataManager.PositionRequiredSkills
                    .Where(prs => prs.PositionId == position.Id)
                    .ToList();

                var qualifiedCandidates = activeEmployees.Count(emp =>
                    requiredSkills.All(reqSkill =>
                        emp.Skills?.Any(es =>
                            es.SkillId == reqSkill.SkillId &&
                            (int)es.CurrentLevel >= reqSkill.RequiredLevel) == true));

                if (qualifiedCandidates == 0)
                    indicators.PositionsWithZeroCandidates++;
            }

            // High priority skill gaps
            var allRequiredSkills = _dataManager.PositionRequiredSkills
                .Where(prs => prs.IsMandatory)
                .Select(prs => prs.SkillId)
                .Distinct()
                .ToList();

            foreach (var skillId in allRequiredSkills)
            {
                var employeesWithSkill = activeEmployees.Count(e =>
                    e.Skills?.Any(es => es.SkillId == skillId && (int)es.CurrentLevel >= 3) == true);

                if (employeesWithSkill < 2)
                    indicators.HighPrioritySkillGaps++;
            }

            // Overall risk level
            var totalRiskScore = indicators.SinglePointOfFailureProcesses * 3 +
                                indicators.ProcessesAtRisk * 5 +
                                indicators.PositionsWithZeroCandidates * 2 +
                                indicators.HighPrioritySkillGaps;

            if (totalRiskScore >= 20)
                indicators.OverallRiskLevel = "Critical";
            else if (totalRiskScore >= 10)
                indicators.OverallRiskLevel = "High";
            else if (totalRiskScore >= 5)
                indicators.OverallRiskLevel = "Medium";
            else
                indicators.OverallRiskLevel = "Low";

            return indicators;
        }

        private RecruitmentStatus CalculateRecruitmentStatus()
        {
            var status = new RecruitmentStatus();

            status.OpenPositions = _dataManager.Positions.Sum(p => p.NumOpenPositions);

            // Estimate average days to fill (would need hire history in real system)

            //!!!ADD LOGIC AND RELATED ATTRIBUTES TO TRACK HIRE DATES IN EMPLOYEE MODEL FOR ACCURATE CALCULATION!!!
            
            status.AverageDaysToFill = 45; // Default estimate

            // Count recent hires (last 6 months)
            var sixMonthsAgo = DateTime.Now.AddMonths(-6);
            var recentHires = _dataManager.Employees
                .Where(e => e.HireDate >= sixMonthsAgo)
                .ToList();

            // Determine internal vs external (estimate based on skills match)
            foreach (var hire in recentHires)
            {
                var position = _dataManager.Positions.FirstOrDefault(p => p.Id == hire.PositionId);
                if (position == null) continue;

                var requiredSkills = _dataManager.PositionRequiredSkills
                    .Where(prs => prs.PositionId == position.Id)
                    .ToList();

                var matchPercent = CalculateSkillMatch(hire, requiredSkills);

                // If they matched >90% of skills, likely internal promotion
                if (matchPercent >= 90)
                    status.InternalHires++;
                else
                    status.ExternalHires++;
            }

            var totalHires = status.InternalHires + status.ExternalHires;
            status.InternalHirePercentage = totalHires > 0 ?
                (double)status.InternalHires / totalHires * 100 : 0;

            return status;
        }

        private double CalculateSkillMatch(Employee employee, List<PositionRequiredSkill> requiredSkills)
        {
            if (!requiredSkills.Any()) return 100;

            var matches = requiredSkills.Count(reqSkill =>
                employee.Skills?.Any(es =>
                    es.SkillId == reqSkill.SkillId &&
                    (int)es.CurrentLevel >= reqSkill.RequiredLevel) == true);

            return (double)matches / requiredSkills.Count * 100;
        }

        private List<SkillDistributionData> GetSkillsDistribution()
        {
            var distribution = new List<SkillDistributionData>();

            var activeEmployees = _dataManager.Employees.Where(e => e.Status == EmployeeStatus.Active).ToList();
            var allSkills = _dataManager.Skills.Take(15).ToList(); // Top 15 skills

            foreach (var skill in allSkills)
            {
                var data = new SkillDistributionData
                {
                    SkillName = skill.Name
                };

                var employeesWithSkill = activeEmployees.Where(e =>
                    e.Skills?.Any(es => es.SkillId == skill.Id) == true).ToList();

                foreach (var emp in employeesWithSkill)
                {
                    var empSkill = emp.Skills.First(es => es.SkillId == skill.Id);
                    switch (empSkill.CurrentLevel)
                    {
                        case SkillDegree.Developing:
                            data.DevelopingCount++;
                            break;
                        case SkillDegree.Competent:
                            data.CompetentCount++;
                            break;
                        case SkillDegree.Advanced:
                            data.AdvancedCount++;
                            break;
                        case SkillDegree.Expert:
                            data.ExpertCount++;
                            break;
                    }
                }

                if (data.DevelopingCount + data.CompetentCount + data.AdvancedCount + data.ExpertCount > 0)
                    distribution.Add(data);
            }

            return distribution.OrderByDescending(d =>
                d.DevelopingCount + d.CompetentCount + d.AdvancedCount + d.ExpertCount).ToList();
        }

        private List<DepartmentCapabilityData> GetDepartmentCapabilities()
        {
            var capabilities = new List<DepartmentCapabilityData>();

            foreach (var department in _dataManager.Departments)
            {
                var report = _reportsService.GenerateProcessCapabilityReport(department.Id);

                capabilities.Add(new DepartmentCapabilityData
                {
                    DepartmentName = department.Name,
                    FullyCoveredPercentage = report.TotalProcesses > 0 ?
                        (double)report.FullyCoveredProcesses / report.TotalProcesses * 100 : 0,
                    PartiallyCoveredPercentage = report.TotalProcesses > 0 ?
                        (double)report.PartiallyCoveredProcesses / report.TotalProcesses * 100 : 0,
                    NoCoveragePercentage = report.TotalProcesses > 0 ?
                        (double)report.NoCoverageProcesses / report.TotalProcesses * 100 : 0
                });
            }

            return capabilities;
        }

        private List<TrainingPipelineData> GetTrainingPipeline()
        {
            var pipeline = new List<TrainingPipelineData>();
                        
            var activeEmployees = _dataManager.Employees.Where(e => e.Status == EmployeeStatus.Active).ToList();

            foreach (var training in _dataManager.Trainings.Take(10))
            {
                var eligibleCount = activeEmployees.Count * 0.25; // 25% eligible

                var skillNames = _dataManager.TrainingSkills
                    .Where(ts => ts.TrainingId == training.Id)
                    .Select(ts => _dataManager.Skills.FirstOrDefault(s => s.Id == ts.SkillId)?.Name ?? "Unknown")
                    .ToList();

                pipeline.Add(new TrainingPipelineData
                {
                    TrainingName = training.Name,
                    ScheduledDate = DateTime.Now.AddDays(new Random().Next(30, 180)), // Random future date

                    //!!CREATE A LOGIC TO DETERMINE WHICH DATE RANGE WILL BE USE IN PIPELINE!!
                    
                    EnrolledEmployees = (int)eligibleCount,
                    SkillsToImprove = skillNames
                });
            }

            return pipeline.OrderBy(p => p.ScheduledDate).ToList();
        }

        private List<VacancyTrendData> GetVacancyTrends()
        {
            var trends = new List<VacancyTrendData>();

            // Generate trend data for last 6 months

            
            for (int i = 5; i >= 0; i--)
            {
                var date = DateTime.Now.AddMonths(-i);

                foreach (var department in _dataManager.Departments.Take(5)) // Top 5 departments
                {
                    var openPositions = _dataManager.Positions
                        .Where(p => p.DepartmentId == department.Id)
                        .Sum(p => p.NumOpenPositions);

                    // Add some variation to simulate trends
                    var variation = new Random(department.Id + i).Next(-2, 3);
                    openPositions = Math.Max(0, openPositions + variation);

                    trends.Add(new VacancyTrendData
                    {
                        Date = date,
                        DepartmentName = department.Name,
                        OpenPositions = openPositions
                    });
                }
            }

            return trends.OrderBy(t => t.Date).ToList();
        }
    }
}